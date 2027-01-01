using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IAdminUserRepository
{
	Task<AdminUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default(CancellationToken));

	Task<int> CountAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task AddAsync(AdminUser user, CancellationToken cancellationToken = default(CancellationToken));
}
