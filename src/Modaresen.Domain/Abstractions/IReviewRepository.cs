using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IReviewRepository : IRepository<Review>
{
	Task<IReadOnlyList<Review>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken));

	Task<bool> ExistsForRequestAsync(Guid contactRequestId, CancellationToken cancellationToken = default(CancellationToken));

	void Remove(Review review);
}
