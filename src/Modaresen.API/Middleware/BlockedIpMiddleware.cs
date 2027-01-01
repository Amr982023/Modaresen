using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Modaresen.Domain.Entities;
using Modaresen.Infrastructure.Persistence;

namespace Modaresen.API.Middleware;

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
		ModaresenDbContext db2 = db;
		IPAddress iPAddress = context.Connection.RemoteIpAddress;
		if (iPAddress != null)
		{
			if (iPAddress.IsIPv4MappedToIPv6)
			{
				iPAddress = iPAddress.MapToIPv4();
			}
			string ip = iPAddress.ToString();
			List<string> list = await _cache.GetOrCreateAsync("blocked-ip-addresses", async delegate(ICacheEntry entry)
			{
				entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30.0);
				return await EntityFrameworkQueryableExtensions.ToListAsync<string>(from b in EntityFrameworkQueryableExtensions.AsNoTracking<BlockedIp>((IQueryable<BlockedIp>)db2.BlockedIps)
					select b.IpAddress, default(CancellationToken));
			});
			if (list != null && list.Contains(ip))
			{
				context.Response.StatusCode = 403;
				context.Response.ContentType = "application/json";
				await context.Response.WriteAsync("{\"code\":\"ip_blocked\",\"messages\":[\"access denied\"]}");
				return;
			}
		}
		await _next(context);
	}
}
