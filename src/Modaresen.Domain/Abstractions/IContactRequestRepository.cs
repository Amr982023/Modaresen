using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IContactRequestRepository : IRepository<ContactRequest>
{
    Task<ContactRequest?> GetOpenForStudentAsync(Guid teacherId, Guid studentUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ContactRequest>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default);
}
