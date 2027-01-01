using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Modaresen.Infrastructure.Persistence;

namespace Modaresen.API.Middleware;

/// <summary>
/// Refuses requests from addresses an operator has blocked. The list is cached for a short
/// window so blocking someone does not cost a database round trip on every request.
/// </summary>
public class BlockedIpMiddleware
{
    private const string CacheKey = "blocked-ip-addresses";
    private readonly RequestDelegate _next;
    private readonly IMemoryCache _cache;

    public BlockedIpMiddleware(RequestDelegate next, IMemoryCache cache)
    {
        _next = next;
        _cache = cache;
    }

    public async Task InvokeAsync(HttpContext context, ModaresenDbContext db)
    {
        var address = context.Connection.RemoteIpAddress;
        if (address is not null)
        {
            if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
            var ip = address.ToString();

            var blocked = await _cache.GetOrCreateAsync(CacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
                return await db.BlockedIps.AsNoTracking().Select(b => b.IpAddress).ToListAsync();
            });

            if (blocked is not null && blocked.Contains(ip))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync("{\"code\":\"ip_blocked\",\"messages\":[\"access denied\"]}");
                return;
            }
        }

        await _next(context);
    }
}
