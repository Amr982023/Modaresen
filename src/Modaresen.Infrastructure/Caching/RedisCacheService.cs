using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Modaresen.Application.Abstractions;
using StackExchange.Redis;

namespace Modaresen.Infrastructure.Caching;

/// <summary>Redis implementation, used only when Cache:Provider is set to redis. Postgres remains the source of truth.</summary>
public class RedisCacheService : ICacheService, IDisposable
{
    private readonly IConnectionMultiplexer _connection;

    public RedisCacheService(IConfiguration configuration)
    {
        var connectionString = configuration["Cache:RedisConnection"]
            ?? throw new InvalidOperationException("Cache:RedisConnection is required when Cache:Provider is redis");

        _connection = ConnectionMultiplexer.Connect(connectionString);
    }

    private IDatabase Db => _connection.GetDatabase();

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var value = await Db.StringGetAsync(key).ConfigureAwait(false);
        return value.IsNullOrEmpty ? default : JsonSerializer.Deserialize<T>(value!);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan timeToLive, CancellationToken cancellationToken = default) =>
        Db.StringSetAsync(key, JsonSerializer.Serialize(value), timeToLive);

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default) =>
        Db.KeyDeleteAsync(key);

    public Task<bool> TryAcquireLockAsync(string key, TimeSpan timeToLive, CancellationToken cancellationToken = default) =>
        Db.StringSetAsync($"lock:{key}", Environment.MachineName, timeToLive, When.NotExists);

    public Task ReleaseLockAsync(string key, CancellationToken cancellationToken = default) =>
        Db.KeyDeleteAsync($"lock:{key}");

    public void Dispose() => _connection.Dispose();
}
