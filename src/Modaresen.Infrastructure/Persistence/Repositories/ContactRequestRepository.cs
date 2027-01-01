using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class ContactRequestRepository : GenericRepository<ContactRequest>, IContactRequestRepository
{
    public ContactRequestRepository(ModaresenDbContext context) : base(context) { }

    public Task<ContactRequest?> GetOpenForStudentAsync(Guid teacherId, Guid studentUserId, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(
            r => r.TeacherId == teacherId
                 && r.StudentUserId == studentUserId
                 && (r.Status == ContactRequestStatus.PendingTeacher || r.Status == ContactRequestStatus.Accepted),
            cancellationToken);

    public async Task<IReadOnlyList<ContactRequest>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking()
            .Where(r => r.TeacherId == teacherId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
}
