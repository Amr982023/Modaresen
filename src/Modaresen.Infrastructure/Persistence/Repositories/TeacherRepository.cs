using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class TeacherRepository : GenericRepository<Teacher>, ITeacherRepository
{
    public TeacherRepository(ModaresenDbContext context) : base(context) { }

    public Task<Teacher?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        Set.AsNoTracking()
            .Include(t => t.HomeArea)
            .Include(t => t.Prices).ThenInclude(p => p.Subject)
            .Include(t => t.Prices).ThenInclude(p => p.Grade)
            .Include(t => t.Prices).ThenInclude(p => p.Area)
            .Include(t => t.Verifications)
            .Include(t => t.Areas).ThenInclude(a => a.Area)
            .FirstOrDefaultAsync(t => t.Slug == slug && t.IsActive, cancellationToken);

    public async Task<(IReadOnlyList<Teacher> Items, int Total)> SearchAsync(
        TeacherSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        // Filtering, ordering and paging happen in the database, never in memory.
        var query = Set.AsNoTracking().Where(t => t.IsActive);

        if (criteria.SubjectId is not null || criteria.GradeId is not null || criteria.AreaId is not null
            || criteria.Mode is not null || criteria.MaxPrice is not null)
        {
            query = query.Where(t => t.Prices.Any(p =>
                (criteria.SubjectId == null || p.SubjectId == criteria.SubjectId) &&
                (criteria.GradeId == null || p.GradeId == criteria.GradeId) &&
                (criteria.AreaId == null || p.AreaId == criteria.AreaId) &&
                (criteria.Mode == null || (int)p.Mode == criteria.Mode) &&
                (criteria.MaxPrice == null || p.PricePerHour <= criteria.MaxPrice)));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Query))
        {
            var term = criteria.Query.Trim();
            query = query.Where(t => t.Name.Contains(term) || t.Headline.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);

        query = criteria.Sort switch
        {
            "price_asc" => query.OrderBy(t => t.Prices.Min(p => p.PricePerHour)),
            "price_desc" => query.OrderByDescending(t => t.Prices.Min(p => p.PricePerHour)),
            _ => query.OrderByDescending(t => t.RatingAverage).ThenByDescending(t => t.ReviewCount)
        };

        var items = await query
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .Include(t => t.Prices).ThenInclude(p => p.Subject)
            .Include(t => t.Prices).ThenInclude(p => p.Grade)
            .Include(t => t.Prices).ThenInclude(p => p.Area)
            .Include(t => t.Verifications)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<IReadOnlyList<Teacher>> GetFeaturedAsync(int take, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking()
            .Where(t => t.IsActive)
            .OrderByDescending(t => t.RatingAverage)
            .ThenByDescending(t => t.ReviewCount)
            .Take(take)
            .Include(t => t.Prices).ThenInclude(p => p.Subject)
            .Include(t => t.Prices).ThenInclude(p => p.Grade)
            .Include(t => t.Prices).ThenInclude(p => p.Area)
            .Include(t => t.Verifications)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        Set.CountAsync(t => t.IsActive, cancellationToken);

    public async Task<IReadOnlyList<Teacher>> GetBillableAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().Where(t => !t.IsDeleted).ToListAsync(cancellationToken);
}
