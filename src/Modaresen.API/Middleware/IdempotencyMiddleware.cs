using System;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Modaresen.Domain.Entities;
using Modaresen.Infrastructure.Persistence;

namespace Modaresen.API.Middleware;

public class IdempotencyMiddleware
{
	public const string HeaderName = "Idempotency-Key";

	private readonly RequestDelegate _next;

	private readonly ILogger<IdempotencyMiddleware> _logger;

	public IdempotencyMiddleware(RequestDelegate next, ILogger<IdempotencyMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	private static bool IsWrite(HttpRequest request)
	{
		if (!HttpMethods.IsPost(request.Method) && !HttpMethods.IsPut(request.Method) && !HttpMethods.IsPatch(request.Method))
		{
			return HttpMethods.IsDelete(request.Method);
		}
		return true;
	}

	public async Task InvokeAsync(HttpContext context, ModaresenDbContext db)
	{
		string key = context.Request.Headers["Idempotency-Key"].ToString();
		if (!IsWrite(context.Request) || string.IsNullOrWhiteSpace(key) || key.Length > 100)
		{
			await _next(context);
			return;
		}
		string path = context.Request.Path.ToString();
		IdempotencyRecord idempotencyRecord = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<IdempotencyRecord>(EntityFrameworkQueryableExtensions.AsNoTracking<IdempotencyRecord>((IQueryable<IdempotencyRecord>)db.IdempotencyRecords), (Expression<Func<IdempotencyRecord, bool>>)((IdempotencyRecord r) => r.Key == key), default(CancellationToken));
		if (idempotencyRecord != null)
		{
			if (!string.Equals(idempotencyRecord.Path, path, StringComparison.OrdinalIgnoreCase))
			{
				context.Response.StatusCode = 409;
				await context.Response.WriteAsJsonAsync(new
				{
					code = "idempotency_key_reused",
					messages = new string[1] { "this key was already used for a different request" }
				});
			}
			else if (!idempotencyRecord.IsComplete)
			{
				context.Response.StatusCode = 409;
				await context.Response.WriteAsJsonAsync(new
				{
					code = "request_in_progress",
					messages = new string[1] { "the first request with this key is still running" }
				});
			}
			else
			{
				context.Response.StatusCode = idempotencyRecord.StatusCode;
				context.Response.ContentType = "application/json";
				await context.Response.WriteAsync(idempotencyRecord.ResponseBody);
			}
			return;
		}
		IdempotencyRecord record = IdempotencyRecord.Start(key, context.Request.Method, path);
		db.IdempotencyRecords.Add(record);
		try
		{
			await ((DbContext)db).SaveChangesAsync(context.RequestAborted);
		}
		catch (DbUpdateException)
		{
			context.Response.StatusCode = 409;
			await context.Response.WriteAsJsonAsync(new
			{
				code = "request_in_progress",
				messages = new string[1] { "the first request with this key is still running" }
			});
			return;
		}
		Stream originalBody = context.Response.Body;
		using MemoryStream buffer = new MemoryStream();
		context.Response.Body = buffer;
		try
		{
			await _next(context);
		}
		finally
		{
			buffer.Position = 0L;
			string body = await new StreamReader(buffer, Encoding.UTF8).ReadToEndAsync();
			context.Response.Body = originalBody;
			record.Complete(context.Response.StatusCode, body);
			try
			{
				await ((DbContext)db).SaveChangesAsync(CancellationToken.None);
			}
			catch (Exception exception)
			{
				_logger.LogWarning(exception, "could not store the idempotent response for {Key}", key);
			}
			await context.Response.WriteAsync(body);
		}
	}
}
