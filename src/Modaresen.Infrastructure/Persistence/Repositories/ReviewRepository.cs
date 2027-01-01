using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class ReviewRepository : GenericRepository<Review>, IReviewRepository, IRepository<Review>
{
	public ReviewRepository(ModaresenDbContext context)
		: base(context)
	{
	}

	public async Task<IReadOnlyList<Review>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<Review>((IQueryable<Review>)(from r in EntityFrameworkQueryableExtensions.AsNoTracking<Review>((IQueryable<Review>)Set)
			where r.TeacherId == teacherId
			orderby r.CreatedAt descending
			select r), cancellationToken);
	}

	public Task<bool> ExistsForRequestAsync(Guid contactRequestId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.AnyAsync<Review>((IQueryable<Review>)Set, (Expression<Func<Review, bool>>)((Review r) => r.ContactRequestId == contactRequestId), cancellationToken);
	}

	public void Remove(Review review)
	{
		Set.Remove(review);
	}
}
