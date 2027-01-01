using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IAdminAuditRepository
{
    Task AddAsync(AdminAuditEntry entry, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAuditEntry>> RecentAsync(int take, CancellationToken cancellationToken = default);
}
