using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IReviewRepository : IRepository<Review>
{
    Task<IReadOnlyList<Review>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default);
    Task<bool> ExistsForRequestAsync(Guid contactRequestId, CancellationToken cancellationToken = default);
    void Remove(Review review);
}
