using Microsoft.EntityFrameworkCore;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence;

/// <summary>
/// The dashboard's read side. Every list is a database projection with paging, so the
/// dashboard stays fast once the directory has thousands of teachers.
/// </summary>
public class AdminQueries : IAdminQueries
{
    private readonly ModaresenDbContext _db;

    public AdminQueries(ModaresenDbContext db) => _db = db;

    private static readonly int VerificationKinds = Enum.GetValues<VerificationKind>().Length;

    private async Task<string> CurrentPeriodAsync(CancellationToken cancellationToken)
    {
        var latest = await _db.FeeCharges.AsNoTracking()
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => f.PeriodLabel)
            .FirstOrDefaultAsync(cancellationToken);

        return latest ?? DateTimeOffset.UtcNow.ToString("yyyy-MM");
    }

    public async Task<AdminOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        var period = await CurrentPeriodAsync(cancellationToken);

        var teachers = _db.Teachers.AsNoTracking();
        var teachersTotal = await teachers.CountAsync(t => !t.IsDeleted, cancellationToken);
        var teachersActive = await teachers.CountAsync(t => !t.IsDeleted && t.IsActive, cancellationToken);
        var teachersHidden = await teachers.CountAsync(t => !t.IsDeleted && !t.IsActive, cancellationToken);
        var teachersDeleted = await teachers.CountAsync(t => t.IsDeleted, cancellationToken);
        var teachersVerified = await teachers.CountAsync(t =>
            !t.IsDeleted && t.Verifications.Count(v => v.IsVerified) == VerificationKinds, cancellationToken);

        var reviewsTotal = await _db.Reviews.AsNoTracking().CountAsync(cancellationToken);
        var ratingAverage = reviewsTotal == 0
            ? 0
            : await _db.Reviews.AsNoTracking().AverageAsync(r => (double)r.Score, cancellationToken);

        var requestRows = await _db.ContactRequests.AsNoTracking()
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        int StatusCount(ContactRequestStatus status) => requestRows.FirstOrDefault(r => r.Status == status)?.Count ?? 0;

        // Amounts are summed in memory: decimal aggregates are not portable across providers.
        var periodFeeRows = await _db.FeeCharges.AsNoTracking()
            .Where(f => f.PeriodLabel == period)
            .Select(f => new { f.Status, f.Amount })
            .ToListAsync(cancellationToken);

        var periodFees = periodFeeRows
            .GroupBy(f => f.Status)
            .Select(g => new { Status = g.Key, Count = g.Count(), Amount = g.Sum(x => x.Amount) })
            .ToList();

        var feesPaid = periodFees.FirstOrDefault(f => f.Status == FeeStatus.Paid);
        var feesDue = periodFees.FirstOrDefault(f => f.Status == FeeStatus.Due);
        var feesWaived = periodFees.FirstOrDefault(f => f.Status == FeeStatus.Waived);

        var blockedIps = await _db.BlockedIps.AsNoTracking().CountAsync(cancellationToken);

        var activity = new List<AdminActivityDto>();
        var audit = await _db.AdminAudit.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt).Take(6).ToListAsync(cancellationToken);
        activity.AddRange(audit.Select(a => new AdminActivityDto("admin", a.Action, $"{a.EntityType} · {a.Detail}", a.CreatedAt)));

        var latestRequests = await _db.ContactRequests.AsNoTracking()
            .OrderByDescending(r => r.CreatedAt).Take(4).ToListAsync(cancellationToken);
        var teacherNames = await _db.Teachers.AsNoTracking()
            .Where(t => latestRequests.Select(r => r.TeacherId).Contains(t.Id))
            .Select(t => new { t.Id, t.Name })
            .ToListAsync(cancellationToken);
        activity.AddRange(latestRequests.Select(r => new AdminActivityDto(
            "request",
            "طلب تواصل جديد",
            $"{r.StudentName} → {teacherNames.FirstOrDefault(t => t.Id == r.TeacherId)?.Name ?? "—"} · {r.Status}",
            r.CreatedAt)));

        return new AdminOverviewDto(
            teachersTotal,
            teachersActive,
            teachersHidden,
            teachersVerified,
            teachersDeleted,
            reviewsTotal,
            Math.Round(ratingAverage, 2),
            requestRows.Sum(r => r.Count),
            StatusCount(ContactRequestStatus.PendingTeacher),
            StatusCount(ContactRequestStatus.Accepted),
            StatusCount(ContactRequestStatus.Confirmed),
            StatusCount(ContactRequestStatus.Declined) + StatusCount(ContactRequestStatus.Cancelled),
            (feesPaid?.Count ?? 0) + (feesDue?.Count ?? 0) + (feesWaived?.Count ?? 0),
            feesPaid?.Count ?? 0,
            feesDue?.Count ?? 0,
            feesWaived?.Count ?? 0,
            feesPaid?.Amount ?? 0,
            feesDue?.Amount ?? 0,
            period,
            periodFees.Sum(f => f.Amount),
            blockedIps,
            activity.OrderByDescending(a => a.At).Take(8).ToList());
    }

    public async Task<PagedResult<AdminTeacherRowDto>> GetTeachersAsync(AdminTeacherFilter filter, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 5, 100);
        var period = string.IsNullOrWhiteSpace(filter.Period) ? await CurrentPeriodAsync(cancellationToken) : filter.Period!;
        var now = DateTimeOffset.UtcNow;

        var query = _db.Teachers.AsNoTracking();

        query = (filter.Status ?? "all").ToLowerInvariant() switch
        {
            "active" => query.Where(t => !t.IsDeleted && t.IsActive),
            "hidden" => query.Where(t => !t.IsDeleted && !t.IsActive),
            "deleted" => query.Where(t => t.IsDeleted),
            _ => query.Where(t => !t.IsDeleted)
        };

        if (filter.Verified is bool verified)
        {
            query = verified
                ? query.Where(t => t.Verifications.Count(v => v.IsVerified) == VerificationKinds)
                : query.Where(t => t.Verifications.Count(v => v.IsVerified) < VerificationKinds);
        }

        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var term = filter.Q.Trim();
            query = query.Where(t => t.Name.Contains(term) || t.Slug.Contains(term) || t.Headline.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(filter.FeeStatus) && filter.FeeStatus != "all")
        {
            query = filter.FeeStatus.ToLowerInvariant() switch
            {
                "paid" => query.Where(t => _db.FeeCharges.Any(f => f.TeacherId == t.Id && f.PeriodLabel == period && f.Status == FeeStatus.Paid)),
                "waived" => query.Where(t => _db.FeeCharges.Any(f => f.TeacherId == t.Id && f.PeriodLabel == period && f.Status == FeeStatus.Waived)),
                "due" => query.Where(t => _db.FeeCharges.Any(f => f.TeacherId == t.Id && f.PeriodLabel == period && f.Status == FeeStatus.Due)),
                "unpaid" => query.Where(t => _db.FeeCharges.Any(f => f.TeacherId == t.Id && f.PeriodLabel == period && f.Status == FeeStatus.Due)),
                _ => query
            };
        }

        var total = await query.CountAsync(cancellationToken);

        query = (filter.Sort ?? "newest").ToLowerInvariant() switch
        {
            "name" => query.OrderBy(t => t.Name),
            "rating" => query.OrderByDescending(t => t.RatingAverage).ThenByDescending(t => t.ReviewCount),
            "fee" => query.OrderBy(t => _db.FeeCharges.Where(f => f.TeacherId == t.Id && f.PeriodLabel == period).Select(f => f.Status).FirstOrDefault()),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        // Raw rows first: status strings and money are derived here, not in SQL, so the same query
        // runs on SQL Server, PostgreSQL and the SQLite the tests use.
        var pageRows = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new
            {
                t.Id,
                t.Slug,
                t.Name,
                t.Headline,
                t.PhotoUrl,
                t.IsActive,
                t.IsDeleted,
                VerifiedCount = t.Verifications.Count(v => v.IsVerified),
                t.RatingAverage,
                t.ReviewCount,
                t.ConfirmedSessions,
                HomeArea = t.HomeArea != null ? t.HomeArea.Name : string.Empty,
                t.YearsExperience,
                t.IsAvailableNow,
                Prices = t.Prices.Select(p => p.PricePerHour).ToList(),
                PriceCount = t.Prices.Count(),
                t.CreatedAt,
                Fee = _db.FeeCharges
                    .Where(f => f.TeacherId == t.Id && f.PeriodLabel == period)
                    .Select(f => new { f.Status, f.Amount, f.DueAt, f.PeriodLabel })
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        var items = pageRows.Select(r => new AdminTeacherRowDto(
            r.Id,
            r.Slug,
            r.Name,
            r.Headline,
            r.PhotoUrl,
            r.IsActive,
            r.IsDeleted,
            r.VerifiedCount == VerificationKinds,
            r.RatingAverage,
            r.ReviewCount,
            r.ConfirmedSessions,
            r.HomeArea,
            r.YearsExperience,
            r.IsAvailableNow,
            r.Prices.Count > 0 ? r.Prices.Min() : (decimal?)null,
            r.PriceCount,
            r.CreatedAt,
            r.Fee is null ? "none"
                : r.Fee.Status == FeeStatus.Paid ? "paid"
                : r.Fee.Status == FeeStatus.Waived ? "waived"
                : r.Fee.DueAt.HasValue && r.Fee.DueAt.Value < now ? "overdue" : "due",
            r.Fee?.Amount,
            r.Fee?.PeriodLabel)).ToList();

        return new PagedResult<AdminTeacherRowDto>(items, total, page, pageSize);
    }

    public async Task<AdminTeacherDetailDto?> GetTeacherAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var teacher = await _db.Teachers.AsNoTracking()
            .Include(t => t.Verifications)
            .Include(t => t.Prices).ThenInclude(p => p.Subject)
            .Include(t => t.Prices).ThenInclude(p => p.Grade)
            .Include(t => t.Prices).ThenInclude(p => p.Area)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (teacher is null) return null;

        return new AdminTeacherDetailDto(
            teacher.Id,
            teacher.Slug,
            teacher.Name,
            teacher.Headline,
            teacher.Bio,
            teacher.YearsExperience,
            teacher.IsAvailableNow,
            teacher.HomeAreaId,
            teacher.IsActive,
            teacher.IsDeleted,
            teacher.IsVerified,
            teacher.PhotoUrl,
            teacher.Verifications.Select(v => new AdminVerificationDto(v.Kind.ToString(), v.Detail, v.IsVerified)).ToList(),
            teacher.Prices.Select(p => new AdminPriceDto(
                p.SubjectId, p.Subject?.Name ?? string.Empty,
                p.GradeId, p.Grade?.Name ?? string.Empty,
                p.AreaId, p.Area?.Name ?? string.Empty,
                p.Mode.ToString(), p.PricePerHour)).ToList());
    }

    public async Task<PagedResult<AdminReviewRowDto>> GetReviewsAsync(string? q, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var query = from r in _db.Reviews.AsNoTracking()
                    join t in _db.Teachers.AsNoTracking() on r.TeacherId equals t.Id
                    join c in _db.ContactRequests.AsNoTracking() on r.ContactRequestId equals c.Id
                    select new { Review = r, TeacherName = t.Name, TeacherSlug = t.Slug, StudentName = c.StudentName };

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(x => x.Review.Text.Contains(term) || x.TeacherName.Contains(term) || x.StudentName.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var rows = await query
            .OrderByDescending(x => x.Review.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AdminReviewRowDto(
                x.Review.Id, x.TeacherName, x.TeacherSlug, x.Review.Score, x.Review.Text, x.StudentName, x.Review.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminReviewRowDto>(rows, total, page, pageSize);
    }

    public async Task<PagedResult<AdminRequestRowDto>> GetRequestsAsync(string? status, string? q, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var query = _db.ContactRequests.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status) && status != "all" && Enum.TryParse<ContactRequestStatus>(status, true, out var parsed))
            query = query.Where(r => r.Status == parsed);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(r => r.StudentName.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new AdminRequestRowDto(
                r.Id,
                _db.Teachers.Where(t => t.Id == r.TeacherId).Select(t => t.Name).FirstOrDefault() ?? "—",
                r.StudentName,
                _db.Subjects.Where(s => s.Id == r.SubjectId).Select(s => s.Name).FirstOrDefault() ?? "—",
                _db.Grades.Where(g => g.Id == r.GradeId).Select(g => g.Name).FirstOrDefault() ?? "—",
                _db.Areas.Where(a => a.Id == r.AreaId).Select(a => a.Name).FirstOrDefault() ?? "—",
                r.Mode == SessionMode.Online ? "أونلاين" : "في البيت",
                r.Status.ToString(),
                r.CreatedAt,
                r.AcceptedAt,
                r.ConfirmedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminRequestRowDto>(rows, total, page, pageSize);
    }

    public async Task<IReadOnlyList<AdminFeeRowDto>> GetFeesAsync(string? period, string? status, string? q, CancellationToken cancellationToken = default)
    {
        var selectedPeriod = string.IsNullOrWhiteSpace(period) ? await CurrentPeriodAsync(cancellationToken) : period!;
        var now = DateTimeOffset.UtcNow;

        var query = from f in _db.FeeCharges.AsNoTracking()
                    join t in _db.Teachers.AsNoTracking() on f.TeacherId equals t.Id
                    where f.PeriodLabel == selectedPeriod
                    select new { Charge = f, TeacherName = t.Name, TeacherSlug = t.Slug };

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(x => x.TeacherName.Contains(term));
        }

        var rows = await query.OrderBy(x => x.TeacherName).ToListAsync(cancellationToken);

        var mapped = rows.Select(x => new AdminFeeRowDto(
            x.Charge.Id,
            x.Charge.TeacherId,
            x.TeacherName,
            x.TeacherSlug,
            x.Charge.PeriodLabel,
            x.Charge.Amount,
            x.Charge.Status == FeeStatus.Paid ? "paid"
                : x.Charge.Status == FeeStatus.Waived ? "waived"
                : x.Charge.DueAt.HasValue && x.Charge.DueAt.Value < now ? "overdue" : "due",
            x.Charge.DueAt,
            x.Charge.PaidAt,
            x.Charge.Note)).ToList();

        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            mapped = status.ToLowerInvariant() switch
            {
                "paid" => mapped.Where(m => m.Status == "paid").ToList(),
                "due" => mapped.Where(m => m.Status == "due").ToList(),
                "overdue" => mapped.Where(m => m.Status == "overdue").ToList(),
                "unpaid" => mapped.Where(m => m.Status is "due" or "overdue").ToList(),
                "waived" => mapped.Where(m => m.Status == "waived").ToList(),
                _ => mapped
            };
        }

        return mapped;
    }

    public async Task<IReadOnlyList<AdminFeePeriodDto>> GetFeePeriodsAsync(CancellationToken cancellationToken = default)
    {
        var chargeRows = await _db.FeeCharges.AsNoTracking()
            .Select(f => new { f.PeriodLabel, f.Status, f.Amount })
            .ToListAsync(cancellationToken);

        var rows = chargeRows
            .GroupBy(f => f.PeriodLabel)
            .Select(g => new AdminFeePeriodDto(
                g.Key,
                g.Count(),
                g.Count(f => f.Status == FeeStatus.Paid),
                g.Count(f => f.Status == FeeStatus.Due),
                g.Where(f => f.Status == FeeStatus.Paid).Sum(f => f.Amount),
                g.Where(f => f.Status == FeeStatus.Due).Sum(f => f.Amount)))
            .ToList();

        return rows.OrderByDescending(r => r.Period).ToList();
    }

    public async Task<IReadOnlyList<AdminBlockedIpDto>> GetBlockedIpsAsync(CancellationToken cancellationToken = default)
    {
        var rows = await _db.BlockedIps.AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new AdminBlockedIpDto(b.Id, b.IpAddress, b.Reason, b.CreatedBy, b.CreatedAt))
            .ToListAsync(cancellationToken);

        return rows;
    }

    public async Task<IReadOnlyList<AdminAuditRowDto>> GetAuditAsync(int take, CancellationToken cancellationToken = default)
    {
        var rows = await _db.AdminAudit.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(Math.Clamp(take, 1, 200))
            .Select(a => new AdminAuditRowDto(a.Id, a.AdminEmail, a.Action, a.EntityType, a.EntityId, a.Detail, a.CreatedAt))
            .ToListAsync(cancellationToken);

        return rows;
    }

    public async Task<AdminLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default)
    {
        var subjects = await _db.Subjects.AsNoTracking().OrderBy(s => s.Id)
            .Select(s => new AdminLookupDto(s.Id, s.Name)).ToListAsync(cancellationToken);
        var grades = await _db.Grades.AsNoTracking().OrderBy(g => g.Id)
            .Select(g => new AdminLookupDto(g.Id, g.Name)).ToListAsync(cancellationToken);
        var areas = await _db.Areas.AsNoTracking().OrderBy(a => a.Id)
            .Select(a => new AdminLookupDto(a.Id, a.Name)).ToListAsync(cancellationToken);
        var periods = await _db.FeeCharges.AsNoTracking()
            .Select(f => f.PeriodLabel).Distinct().ToListAsync(cancellationToken);

        return new AdminLookupsDto(subjects, grades, areas, periods.OrderByDescending(p => p).ToList());
    }
}
