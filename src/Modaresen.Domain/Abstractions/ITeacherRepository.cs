using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public record TeacherSearchCriteria(
    int? SubjectId,
    int? GradeId,
    int? AreaId,
    int? Mode,
    decimal? MaxPrice,
    string? Query,
    string Sort,
    int Page,
    int PageSize);

public interface ITeacherRepository : IRepository<Teacher>
{
    Task<Teacher?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Teacher> Items, int Total)> SearchAsync(TeacherSearchCriteria criteria, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Teacher>> GetFeaturedAsync(int take, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    /// <summary>Teachers a fee can be charged to: everything that has not been deleted.</summary>
    Task<IReadOnlyList<Teacher>> GetBillableAsync(CancellationToken cancellationToken = default);
}
