using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class AdminAuditRepository : IAdminAuditRepository
{
	private readonly ModaresenDbContext _context;

	public AdminAuditRepository(ModaresenDbContext context)
	{
		_context = context;
	}

	public async Task AddAsync(AdminAuditEntry entry, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _context.AdminAudit.AddAsync(entry, cancellationToken);
	}

	public async Task<IReadOnlyList<AdminAuditEntry>> RecentAsync(int take, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<AdminAuditEntry>((from a in EntityFrameworkQueryableExtensions.AsNoTracking<AdminAuditEntry>((IQueryable<AdminAuditEntry>)_context.AdminAudit)
			orderby a.CreatedAt descending
			select a).Take(take), cancellationToken);
	}
}
