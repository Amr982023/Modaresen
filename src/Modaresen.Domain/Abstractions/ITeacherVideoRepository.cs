using System;
using System.Threading;
using System.Threading.Tasks;

namespace Modaresen.Domain.Abstractions;

public interface ITeacherVideoRepository
{
	Task<Guid?> GetTeacherIdAsync(Guid videoId, CancellationToken cancellationToken = default(CancellationToken));
}
