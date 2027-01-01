using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Modaresen.API.Middleware;

public class SecurityHeadersMiddleware
{
	private readonly RequestDelegate _next;

	public SecurityHeadersMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public Task InvokeAsync(HttpContext context)
	{
		IHeaderDictionary headers = context.Response.Headers;
		headers["X-Content-Type-Options"] = "nosniff";
		headers["X-Frame-Options"] = "DENY";
		headers["Referrer-Policy"] = "no-referrer";
		headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
		headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
		headers.Remove("X-Powered-By");
		headers.Remove("Server");
		return _next(context);
	}
}
