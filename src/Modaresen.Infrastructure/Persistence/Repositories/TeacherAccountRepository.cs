using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class TeacherAccountRepository : ITeacherAccountRepository
{
	private readonly ModaresenDbContext _context;

	public TeacherAccountRepository(ModaresenDbContext context)
	{
		_context = context;
	}

	public Task<TeacherAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<TeacherAccount>((IQueryable<TeacherAccount>)_context.TeacherAccounts, (Expression<Func<TeacherAccount, bool>>)((TeacherAccount a) => a.Id == id), cancellationToken);
	}

	public Task<TeacherAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default(CancellationToken))
	{
		string normalized = email.Trim().ToLowerInvariant();
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<TeacherAccount>((IQueryable<TeacherAccount>)_context.TeacherAccounts, (Expression<Func<TeacherAccount, bool>>)((TeacherAccount a) => a.Email == normalized), cancellationToken);
	}

	public Task<TeacherAccount?> GetByTeacherIdAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<TeacherAccount>((IQueryable<TeacherAccount>)_context.TeacherAccounts, (Expression<Func<TeacherAccount, bool>>)((TeacherAccount a) => a.TeacherId == teacherId), cancellationToken);
	}

	public async Task AddAsync(TeacherAccount account, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _context.TeacherAccounts.AddAsync(account, cancellationToken);
	}
}
