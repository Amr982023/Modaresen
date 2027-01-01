using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IAdminAuditRepository
{
	Task AddAsync(AdminAuditEntry entry, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<AdminAuditEntry>> RecentAsync(int take, CancellationToken cancellationToken = default(CancellationToken));
}
