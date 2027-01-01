namespace Modaresen.API.Middleware;

/// <summary>
/// The headers a browser needs to keep the API from being framed, sniffed or cached in a way
/// that leaks data. The API only ever returns JSON, so the policy stays strict.
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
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
