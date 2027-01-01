using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(ModaresenDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Review>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking()
            .Where(r => r.TeacherId == teacherId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsForRequestAsync(Guid contactRequestId, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(r => r.ContactRequestId == contactRequestId, cancellationToken);

    public void Remove(Review review) => Set.Remove(review);
}
