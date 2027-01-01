using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure.Caching;

public class MemoryCacheService : ICacheService
{
	private static readonly ConcurrentDictionary<string, byte> Locks = new ConcurrentDictionary<string, byte>();

	private readonly IMemoryCache _cache;

	public MemoryCacheService(IMemoryCache cache)
	{
		_cache = cache;
	}

	public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default(CancellationToken))
	{
		T value;
		return Task.FromResult(_cache.TryGetValue<T>(key, out value) ? value : default(T));
	}

	public Task SetAsync<T>(string key, T value, TimeSpan timeToLive, CancellationToken cancellationToken = default(CancellationToken))
	{
		_cache.Set(key, value, timeToLive);
		return Task.CompletedTask;
	}

	public Task RemoveAsync(string key, CancellationToken cancellationToken = default(CancellationToken))
	{
		_cache.Remove(key);
		return Task.CompletedTask;
	}

	public Task<bool> TryAcquireLockAsync(string key, TimeSpan timeToLive, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Task.FromResult(Locks.TryAdd(key, 0));
	}

	public Task ReleaseLockAsync(string key, CancellationToken cancellationToken = default(CancellationToken))
	{
		Locks.TryRemove(key, out var _);
		return Task.CompletedTask;
	}
}
