using System;
using System.Threading;
using System.Threading.Tasks;

namespace Modaresen.Application.Abstractions;

public interface ICacheService
{
	Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default(CancellationToken));

	Task SetAsync<T>(string key, T value, TimeSpan timeToLive, CancellationToken cancellationToken = default(CancellationToken));

	Task RemoveAsync(string key, CancellationToken cancellationToken = default(CancellationToken));

	Task<bool> TryAcquireLockAsync(string key, TimeSpan timeToLive, CancellationToken cancellationToken = default(CancellationToken));

	Task ReleaseLockAsync(string key, CancellationToken cancellationToken = default(CancellationToken));
}
