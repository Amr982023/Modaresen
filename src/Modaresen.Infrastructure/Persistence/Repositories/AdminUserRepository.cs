using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
	private readonly ModaresenDbContext _context;

	public AdminUserRepository(ModaresenDbContext context)
	{
		_context = context;
	}

	public Task<AdminUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default(CancellationToken))
	{
		string normalized = email.Trim().ToLowerInvariant();
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<AdminUser>((IQueryable<AdminUser>)_context.AdminUsers, (Expression<Func<AdminUser, bool>>)((AdminUser u) => u.Email == normalized), cancellationToken);
	}

	public Task<int> CountAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.CountAsync<AdminUser>((IQueryable<AdminUser>)_context.AdminUsers, cancellationToken);
	}

	public async Task AddAsync(AdminUser user, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _context.AdminUsers.AddAsync(user, cancellationToken);
	}
}
