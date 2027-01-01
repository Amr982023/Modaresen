using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
	protected readonly ModaresenDbContext Context;

	protected readonly DbSet<T> Set;

	public GenericRepository(ModaresenDbContext context)
	{
		Context = context;
		Set = ((DbContext)context).Set<T>();
	}

	public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<T>((IQueryable<T>)Set, (Expression<Func<T, bool>>)((T e) => EF.Property<Guid>((object)e, "Id") == id), cancellationToken);
	}

	public async Task AddAsync(T entity, CancellationToken cancellationToken = default(CancellationToken))
	{
		await Set.AddAsync(entity, cancellationToken);
	}

	public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.AnyAsync<T>((IQueryable<T>)Set, predicate, cancellationToken);
	}
}
