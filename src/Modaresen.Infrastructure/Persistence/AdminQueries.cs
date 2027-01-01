using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence;

public class AdminQueries : IAdminQueries
{
	private readonly ModaresenDbContext _db;

	private static readonly int VerificationKinds = Enum.GetValues<VerificationKind>().Length;

	public AdminQueries(ModaresenDbContext db)
	{
		_db = db;
	}

	private async Task<string> CurrentPeriodAsync(CancellationToken cancellationToken)
	{
		return (await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<string>(from f in EntityFrameworkQueryableExtensions.AsNoTracking<FeeCharge>((IQueryable<FeeCharge>)_db.FeeCharges)
			orderby f.CreatedAt descending
			select f.PeriodLabel, cancellationToken)) ?? DateTimeOffset.UtcNow.ToString("yyyy-MM");
	}

	public async Task<AdminOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		string period = await CurrentPeriodAsync(cancellationToken);
		IQueryable<Teacher> teachers = EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_db.Teachers);
		int teachersTotal = await EntityFrameworkQueryableExtensions.CountAsync<Teacher>(teachers, (Expression<Func<Teacher, bool>>)((Teacher t) => !t.IsDeleted), cancellationToken);
		int teachersActive = await EntityFrameworkQueryableExtensions.CountAsync<Teacher>(teachers, (Expression<Func<Teacher, bool>>)((Teacher t) => !t.IsDeleted && t.IsActive), cancellationToken);
		int teachersHidden = await EntityFrameworkQueryableExtensions.CountAsync<Teacher>(teachers, (Expression<Func<Teacher, bool>>)((Teacher t) => !t.IsDeleted && !t.IsActive), cancellationToken);
		int teachersDeleted = await EntityFrameworkQueryableExtensions.CountAsync<Teacher>(teachers, (Expression<Func<Teacher, bool>>)((Teacher t) => t.IsDeleted), cancellationToken);
		int teachersVerified = await EntityFrameworkQueryableExtensions.CountAsync<Teacher>(teachers, (Expression<Func<Teacher, bool>>)((Teacher t) => !t.IsDeleted && t.Verifications.Count((VerificationRecord v) => v.IsVerified) == VerificationKinds), cancellationToken);
		int reviewsTotal = await EntityFrameworkQueryableExtensions.CountAsync<Review>(EntityFrameworkQueryableExtensions.AsNoTracking<Review>((IQueryable<Review>)_db.Reviews), cancellationToken);
		double num = ((reviewsTotal != 0) ? (await EntityFrameworkQueryableExtensions.AverageAsync<Review>(EntityFrameworkQueryableExtensions.AsNoTracking<Review>((IQueryable<Review>)_db.Reviews), (Expression<Func<Review, double>>)((Review r) => r.Score), cancellationToken)) : 0.0);
		double ratingAverage = num;
		var requestRows = await EntityFrameworkQueryableExtensions.ToListAsync(from r in EntityFrameworkQueryableExtensions.AsNoTracking<ContactRequest>((IQueryable<ContactRequest>)_db.ContactRequests)
			group r by r.Status into g
			select new
			{
				Status = g.Key,
				Count = g.Count()
			}, cancellationToken);
		var periodFees = (from f in await EntityFrameworkQueryableExtensions.ToListAsync(from f in EntityFrameworkQueryableExtensions.AsNoTracking<FeeCharge>((IQueryable<FeeCharge>)_db.FeeCharges)
				where f.PeriodLabel == period
				select new { f.Status, f.Amount }, cancellationToken)
			group f by f.Status into g
			select new
			{
				Status = g.Key,
				Count = g.Count(),
				Amount = g.Sum(x => x.Amount)
			}).ToList();
		var feesPaid = periodFees.FirstOrDefault(f => f.Status == FeeStatus.Paid);
		var feesDue = periodFees.FirstOrDefault(f => f.Status == FeeStatus.Due);
		var feesWaived = periodFees.FirstOrDefault(f => f.Status == FeeStatus.Waived);
		int blockedIps = await EntityFrameworkQueryableExtensions.CountAsync<BlockedIp>(EntityFrameworkQueryableExtensions.AsNoTracking<BlockedIp>((IQueryable<BlockedIp>)_db.BlockedIps), cancellationToken);
		List<AdminActivityDto> activity = new List<AdminActivityDto>();
		activity.AddRange((await EntityFrameworkQueryableExtensions.ToListAsync<AdminAuditEntry>((from a in EntityFrameworkQueryableExtensions.AsNoTracking<AdminAuditEntry>((IQueryable<AdminAuditEntry>)_db.AdminAudit)
			orderby a.CreatedAt descending
			select a).Take(6), cancellationToken)).Select((AdminAuditEntry a) => new AdminActivityDto("admin", a.Action, a.EntityType + " · " + a.Detail, a.CreatedAt)));
		List<ContactRequest> latestRequests = await EntityFrameworkQueryableExtensions.ToListAsync<ContactRequest>((from r in EntityFrameworkQueryableExtensions.AsNoTracking<ContactRequest>((IQueryable<ContactRequest>)_db.ContactRequests)
			orderby r.CreatedAt descending
			select r).Take(4), cancellationToken);
		var teacherNames = await EntityFrameworkQueryableExtensions.ToListAsync(from t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_db.Teachers)
			where latestRequests.Select((ContactRequest r) => r.TeacherId).Contains(t.Id)
			select new { t.Id, t.Name }, cancellationToken);
		activity.AddRange(latestRequests.Select((ContactRequest r) => new AdminActivityDto("request", "طلب تواصل جديد", $"{r.StudentName} → {teacherNames.FirstOrDefault(t => t.Id == r.TeacherId)?.Name ?? "—"} · {r.Status}", r.CreatedAt)));
		return new AdminOverviewDto(teachersTotal, teachersActive, teachersHidden, teachersVerified, teachersDeleted, reviewsTotal, Math.Round(ratingAverage, 2), requestRows.Sum(r => r.Count), StatusCount(ContactRequestStatus.PendingTeacher), StatusCount(ContactRequestStatus.Accepted), StatusCount(ContactRequestStatus.Confirmed), StatusCount(ContactRequestStatus.Declined) + StatusCount(ContactRequestStatus.Cancelled), (feesPaid?.Count ?? 0) + (feesDue?.Count ?? 0) + (feesWaived?.Count ?? 0), feesPaid?.Count ?? 0, feesDue?.Count ?? 0, feesWaived?.Count ?? 0, feesPaid?.Amount ?? 0m, feesDue?.Amount ?? 0m, period, periodFees.Sum(f => f.Amount), blockedIps, activity.OrderByDescending((AdminActivityDto a) => a.At).Take(8).ToList());
		int StatusCount(ContactRequestStatus status)
		{
			return requestRows.FirstOrDefault(r => r.Status == status)?.Count ?? 0;
		}
	}

	public async Task<PagedResult<AdminTeacherRowDto>> GetTeachersAsync(AdminTeacherFilter filter, CancellationToken cancellationToken = default(CancellationToken))
	{
		int page = Math.Max(1, filter.Page);
		int pageSize = Math.Clamp(filter.PageSize, 5, 100);
		string text = ((!string.IsNullOrWhiteSpace(filter.Period)) ? filter.Period : (await CurrentPeriodAsync(cancellationToken)));
		string period = text;
		DateTimeOffset now = DateTimeOffset.UtcNow;
		IQueryable<Teacher> query = EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_db.Teachers);
		query = (filter.Status ?? "all").ToLowerInvariant() switch
		{
			"active" => query.Where((Teacher t) => !t.IsDeleted && t.IsActive), 
			"hidden" => query.Where((Teacher t) => !t.IsDeleted && !t.IsActive), 
			"deleted" => query.Where((Teacher t) => t.IsDeleted), 
			"pending" => query.Where((Teacher t) => !t.IsDeleted && (int)t.PublicationStatus == 0), 
			"approved" => query.Where((Teacher t) => !t.IsDeleted && (int)t.PublicationStatus == 1), 
			"rejected" => query.Where((Teacher t) => !t.IsDeleted && (int)t.PublicationStatus == 2), 
			_ => query.Where((Teacher t) => !t.IsDeleted), 
		};
		bool? verified = filter.Verified;
		if (verified.HasValue)
		{
			query = (verified.GetValueOrDefault() ? query.Where((Teacher t) => t.Verifications.Count((VerificationRecord v) => v.IsVerified) == VerificationKinds) : query.Where((Teacher t) => t.Verifications.Count((VerificationRecord v) => v.IsVerified) < VerificationKinds));
		}
		if (!string.IsNullOrWhiteSpace(filter.Q))
		{
			string term = filter.Q.Trim();
			query = query.Where((Teacher t) => t.Name.Contains(term) || t.Slug.Contains(term) || t.Headline.Contains(term));
		}
		if (!string.IsNullOrWhiteSpace(filter.FeeStatus) && filter.FeeStatus != "all")
		{
			query = filter.FeeStatus.ToLowerInvariant() switch
			{
				"paid" => query.Where((Teacher t) => ((IQueryable<FeeCharge>)_db.FeeCharges).Any((FeeCharge f) => f.TeacherId == t.Id && f.PeriodLabel == period && (int)f.Status == 1)), 
				"waived" => query.Where((Teacher t) => ((IQueryable<FeeCharge>)_db.FeeCharges).Any((FeeCharge f) => f.TeacherId == t.Id && f.PeriodLabel == period && (int)f.Status == 2)), 
				"due" => query.Where((Teacher t) => ((IQueryable<FeeCharge>)_db.FeeCharges).Any((FeeCharge f) => f.TeacherId == t.Id && f.PeriodLabel == period && (int)f.Status == 0)), 
				"unpaid" => query.Where((Teacher t) => ((IQueryable<FeeCharge>)_db.FeeCharges).Any((FeeCharge f) => f.TeacherId == t.Id && f.PeriodLabel == period && (int)f.Status == 0)), 
				_ => query, 
			};
		}
		return new PagedResult<AdminTeacherRowDto>(Total: await EntityFrameworkQueryableExtensions.CountAsync<Teacher>(query, cancellationToken), Items: (await EntityFrameworkQueryableExtensions.ToListAsync(from t in ((filter.Sort ?? "newest").ToLowerInvariant() switch
			{
				"name" => query.OrderBy((Teacher t) => t.Name), 
				"rating" => from t in query
					orderby t.RatingAverage descending, t.ReviewCount descending
					select t, 
				"fee" => query.OrderBy((Teacher t) => (from f in (IQueryable<FeeCharge>)_db.FeeCharges
					where f.TeacherId == t.Id && f.PeriodLabel == period
					select f.Status).FirstOrDefault()), 
				_ => query.OrderByDescending((Teacher t) => t.CreatedAt), 
			}).Skip((page - 1) * pageSize).Take(pageSize)
			select new
			{
				Id = t.Id,
				Slug = t.Slug,
				Name = t.Name,
				Headline = t.Headline,
				PhotoUrl = t.PhotoUrl,
				IsActive = t.IsActive,
				IsDeleted = t.IsDeleted,
				VerifiedCount = t.Verifications.Count((VerificationRecord v) => v.IsVerified),
				RatingAverage = t.RatingAverage,
				ReviewCount = t.ReviewCount,
				ConfirmedSessions = t.ConfirmedSessions,
				HomeArea = ((t.HomeArea != null) ? t.HomeArea.Name : string.Empty),
				YearsExperience = t.YearsExperience,
				IsAvailableNow = t.IsAvailableNow,
				Prices = t.Prices.Select((TeacherPrice p) => p.PricePerHour).ToList(),
				PriceCount = t.Prices.Count(),
				CreatedAt = t.CreatedAt,
				PublicationStatus = t.PublicationStatus,
				RejectionReason = t.RejectionReason,
				PhoneNumber = t.PhoneNumber,
				PhoneVisibility = t.PhoneVisibility,
				Fee = (from f in (IQueryable<FeeCharge>)_db.FeeCharges
					where f.TeacherId == t.Id && f.PeriodLabel == period
					select new { f.Status, f.Amount, f.DueAt, f.PeriodLabel }).FirstOrDefault()
			}, cancellationToken)).Select(r => new AdminTeacherRowDto(r.Id, r.Slug, r.Name, r.Headline, r.PhotoUrl, r.IsActive, r.IsDeleted, r.VerifiedCount == VerificationKinds, r.RatingAverage, r.ReviewCount, r.ConfirmedSessions, r.HomeArea, r.YearsExperience, r.IsAvailableNow, (r.Prices.Count > 0) ? new decimal?(r.Prices.Min()) : null, r.PriceCount, r.CreatedAt, (r.Fee == null) ? "none" : ((r.Fee.Status == FeeStatus.Paid) ? "paid" : ((r.Fee.Status == FeeStatus.Waived) ? "waived" : ((r.Fee.DueAt.HasValue && r.Fee.DueAt.Value < now) ? "overdue" : "due"))), r.Fee?.Amount, r.Fee?.PeriodLabel, r.PublicationStatus.ToString(), r.RejectionReason, r.PhoneNumber, r.PhoneVisibility.ToString())).ToList(), Page: page, PageSize: pageSize);
	}

	public async Task<AdminTeacherDetailDto?> GetTeacherAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		Teacher teacher = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Teacher>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Area>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Grade>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Subject>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherVideo>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<VerificationRecord>>(EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_db.Teachers), (Expression<Func<Teacher, IReadOnlyCollection<VerificationRecord>>>)((Teacher t) => t.Verifications)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherVideo>>>)((Teacher t) => t.Videos)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Subject>>)((TeacherPrice p) => p.Subject)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Grade>>)((TeacherPrice p) => p.Grade)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Area>>)((TeacherPrice p) => p.Area)), (Expression<Func<Teacher, bool>>)((Teacher t) => t.Id == id), cancellationToken);
		if (teacher == null)
		{
			return null;
		}
		return new AdminTeacherDetailDto(teacher.Id, teacher.Slug, teacher.Name, teacher.Headline, teacher.Bio, teacher.YearsExperience, teacher.IsAvailableNow, teacher.HomeAreaId, teacher.IsActive, teacher.IsDeleted, teacher.IsVerified, teacher.PhotoUrl, teacher.Verifications.Select((VerificationRecord v) => new AdminVerificationDto(v.Kind.ToString(), v.Detail, v.IsVerified)).ToList(), teacher.Prices.Select((TeacherPrice p) => new AdminPriceDto(p.SubjectId, p.Subject?.Name ?? string.Empty, p.GradeId, p.Grade?.Name ?? string.Empty, p.AreaId, p.Area?.Name ?? string.Empty, p.Mode.ToString(), p.PricePerHour)).ToList(), teacher.PhoneNumber, teacher.PhoneVisibility.ToString(), teacher.PublicationStatus.ToString(), teacher.RejectionReason, (from v in teacher.Videos
			orderby v.Position
			select new AdminVideoDto(v.Id, v.VideoId, v.Title, "https://www.youtube.com/watch?v=" + v.VideoId)).ToList());
	}

	public async Task<PagedResult<AdminReviewRowDto>> GetReviewsAsync(string? q, int page, int pageSize, CancellationToken cancellationToken = default(CancellationToken))
	{
		page = Math.Max(1, page);
		pageSize = Math.Clamp(pageSize, 5, 100);
		var query = from r in EntityFrameworkQueryableExtensions.AsNoTracking<Review>((IQueryable<Review>)_db.Reviews)
			join t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_db.Teachers) on r.TeacherId equals t.Id
			join c in EntityFrameworkQueryableExtensions.AsNoTracking<ContactRequest>((IQueryable<ContactRequest>)_db.ContactRequests) on r.ContactRequestId equals c.Id
			select new
			{
				Review = r,
				TeacherName = t.Name,
				TeacherSlug = t.Slug,
				StudentName = c.StudentName
			};
		if (!string.IsNullOrWhiteSpace(q))
		{
			string term = q.Trim();
			query = query.Where(x => x.Review.Text.Contains(term) || x.TeacherName.Contains(term) || x.StudentName.Contains(term));
		}
		return new PagedResult<AdminReviewRowDto>(Total: await EntityFrameworkQueryableExtensions.CountAsync(query, cancellationToken), Items: await EntityFrameworkQueryableExtensions.ToListAsync<AdminReviewRowDto>(from x in query.OrderByDescending(x => x.Review.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
			select new AdminReviewRowDto(x.Review.Id, x.TeacherName, x.TeacherSlug, x.Review.Score, x.Review.Text, x.StudentName, x.Review.CreatedAt), cancellationToken), Page: page, PageSize: pageSize);
	}

	public async Task<PagedResult<AdminRequestRowDto>> GetRequestsAsync(string? status, string? q, int page, int pageSize, CancellationToken cancellationToken = default(CancellationToken))
	{
		page = Math.Max(1, page);
		pageSize = Math.Clamp(pageSize, 5, 100);
		IQueryable<ContactRequest> query = EntityFrameworkQueryableExtensions.AsNoTracking<ContactRequest>((IQueryable<ContactRequest>)_db.ContactRequests);
		if (!string.IsNullOrWhiteSpace(status) && status != "all" && Enum.TryParse<ContactRequestStatus>(status, ignoreCase: true, out var parsed))
		{
			query = query.Where((ContactRequest r) => (int)r.Status == (int)parsed);
		}
		if (!string.IsNullOrWhiteSpace(q))
		{
			string term = q.Trim();
			query = query.Where((ContactRequest r) => r.StudentName.Contains(term));
		}
		return new PagedResult<AdminRequestRowDto>(Total: await EntityFrameworkQueryableExtensions.CountAsync<ContactRequest>(query, cancellationToken), Items: await EntityFrameworkQueryableExtensions.ToListAsync<AdminRequestRowDto>(from r in query.OrderByDescending((ContactRequest r) => r.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
			select new AdminRequestRowDto(r.Id, (from t in (IQueryable<Teacher>)_db.Teachers
				where t.Id == r.TeacherId
				select t.Name).FirstOrDefault() ?? "—", r.StudentName, (from s in (IQueryable<Subject>)_db.Subjects
				where s.Id == r.SubjectId
				select s.Name).FirstOrDefault() ?? "—", (from g in (IQueryable<Grade>)_db.Grades
				where g.Id == r.GradeId
				select g.Name).FirstOrDefault() ?? "—", (from a in (IQueryable<Area>)_db.Areas
				where a.Id == r.AreaId
				select a.Name).FirstOrDefault() ?? "—", ((int)r.Mode == 2) ? "أونلاين" : "في البيت", r.Status.ToString(), r.CreatedAt, r.AcceptedAt, r.ConfirmedAt), cancellationToken), Page: page, PageSize: pageSize);
	}

	public async Task<IReadOnlyList<AdminFeeRowDto>> GetFeesAsync(string? period, string? status, string? q, CancellationToken cancellationToken = default(CancellationToken))
	{
		string text = ((!string.IsNullOrWhiteSpace(period)) ? period : (await CurrentPeriodAsync(cancellationToken)));
		string selectedPeriod = text;
		DateTimeOffset now = DateTimeOffset.UtcNow;
		var source = from f in EntityFrameworkQueryableExtensions.AsNoTracking<FeeCharge>((IQueryable<FeeCharge>)_db.FeeCharges)
			join t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_db.Teachers) on f.TeacherId equals t.Id
			where f.PeriodLabel == selectedPeriod
			select new
			{
				Charge = f,
				TeacherName = t.Name,
				TeacherSlug = t.Slug
			};
		if (!string.IsNullOrWhiteSpace(q))
		{
			string term = q.Trim();
			source = source.Where(x => x.TeacherName.Contains(term));
		}
		List<AdminFeeRowDto> list = (await EntityFrameworkQueryableExtensions.ToListAsync(source.OrderBy(x => x.TeacherName), cancellationToken)).Select(x => new AdminFeeRowDto(x.Charge.Id, x.Charge.TeacherId, x.TeacherName, x.TeacherSlug, x.Charge.PeriodLabel, x.Charge.Amount, (x.Charge.Status == FeeStatus.Paid) ? "paid" : ((x.Charge.Status == FeeStatus.Waived) ? "waived" : ((x.Charge.DueAt.HasValue && x.Charge.DueAt.Value < now) ? "overdue" : "due")), x.Charge.DueAt, x.Charge.PaidAt, x.Charge.Note)).ToList();
		if (!string.IsNullOrWhiteSpace(status) && status != "all")
		{
			list = status.ToLowerInvariant() switch
			{
				"paid" => list.Where((AdminFeeRowDto m) => m.Status == "paid").ToList(), 
				"due" => list.Where((AdminFeeRowDto m) => m.Status == "due").ToList(), 
				"overdue" => list.Where((AdminFeeRowDto m) => m.Status == "overdue").ToList(), 
				"unpaid" => list.Where(delegate(AdminFeeRowDto m)
				{
					string status2 = m.Status;
					return (status2 == "due" || status2 == "overdue") ? true : false;
				}).ToList(), 
				"waived" => list.Where((AdminFeeRowDto m) => m.Status == "waived").ToList(), 
				_ => list, 
			};
		}
		return list;
	}

	public async Task<IReadOnlyList<AdminFeePeriodDto>> GetFeePeriodsAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return (from r in (from f in await EntityFrameworkQueryableExtensions.ToListAsync(from f in EntityFrameworkQueryableExtensions.AsNoTracking<FeeCharge>((IQueryable<FeeCharge>)_db.FeeCharges)
					select new { f.PeriodLabel, f.Status, f.Amount }, cancellationToken)
				group f by f.PeriodLabel into g
				select new AdminFeePeriodDto(g.Key, g.Count(), g.Count(f => f.Status == FeeStatus.Paid), g.Count(f => f.Status == FeeStatus.Due), g.Where(f => f.Status == FeeStatus.Paid).Sum(f => f.Amount), g.Where(f => f.Status == FeeStatus.Due).Sum(f => f.Amount))).ToList()
			orderby r.Period descending
			select r).ToList();
	}

	public async Task<IReadOnlyList<AdminBlockedIpDto>> GetBlockedIpsAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<AdminBlockedIpDto>(from b in EntityFrameworkQueryableExtensions.AsNoTracking<BlockedIp>((IQueryable<BlockedIp>)_db.BlockedIps)
			orderby b.CreatedAt descending
			select new AdminBlockedIpDto(b.Id, b.IpAddress, b.Reason, b.CreatedBy, b.CreatedAt), cancellationToken);
	}

	public async Task<IReadOnlyList<AdminAuditRowDto>> GetAuditAsync(int take, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<AdminAuditRowDto>(from a in (from a in EntityFrameworkQueryableExtensions.AsNoTracking<AdminAuditEntry>((IQueryable<AdminAuditEntry>)_db.AdminAudit)
				orderby a.CreatedAt descending
				select a).Take(Math.Clamp(take, 1, 200))
			select new AdminAuditRowDto(a.Id, a.AdminEmail, a.Action, a.EntityType, a.EntityId, a.Detail, a.CreatedAt), cancellationToken);
	}

	public async Task<AdminLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return new AdminLookupsDto(await EntityFrameworkQueryableExtensions.ToListAsync<AdminLookupDto>(from s in EntityFrameworkQueryableExtensions.AsNoTracking<Subject>((IQueryable<Subject>)_db.Subjects)
			orderby s.Id
			select new AdminLookupDto(s.Id, s.Name), cancellationToken), await EntityFrameworkQueryableExtensions.ToListAsync<AdminLookupDto>(from g in EntityFrameworkQueryableExtensions.AsNoTracking<Grade>((IQueryable<Grade>)_db.Grades)
			orderby g.Id
			select new AdminLookupDto(g.Id, g.Name), cancellationToken), await EntityFrameworkQueryableExtensions.ToListAsync<AdminLookupDto>(from a in EntityFrameworkQueryableExtensions.AsNoTracking<Area>((IQueryable<Area>)_db.Areas)
			orderby a.Id
			select new AdminLookupDto(a.Id, a.Name), cancellationToken), (await EntityFrameworkQueryableExtensions.ToListAsync<string>((from f in EntityFrameworkQueryableExtensions.AsNoTracking<FeeCharge>((IQueryable<FeeCharge>)_db.FeeCharges)
			select f.PeriodLabel).Distinct(), cancellationToken)).OrderByDescending((string p) => p).ToList());
	}
}
