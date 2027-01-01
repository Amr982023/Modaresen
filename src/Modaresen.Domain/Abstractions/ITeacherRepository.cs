using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface ITeacherRepository : IRepository<Teacher>
{
	Task<Teacher?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default(CancellationToken));

	Task<Teacher?> GetWithVerificationsAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<Teacher?> GetWithVideosAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<(IReadOnlyList<Teacher> Items, int Total)> SearchAsync(TeacherSearchCriteria criteria, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<Teacher>> GetFeaturedAsync(int take, CancellationToken cancellationToken = default(CancellationToken));

	Task<int> CountAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<Teacher>> GetBillableAsync(CancellationToken cancellationToken = default(CancellationToken));
}
