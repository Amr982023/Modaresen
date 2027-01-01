using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Modaresen.Domain.Abstractions;

public interface IRepository<T> where T : class
{
	Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task AddAsync(T entity, CancellationToken cancellationToken = default(CancellationToken));

	Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken));
}
