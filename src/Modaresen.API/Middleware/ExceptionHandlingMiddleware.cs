using System.Net;
using System.Text.Json;
using FluentValidation;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Common;

namespace Modaresen.API.Middleware;

/// <summary>One place that turns exceptions into consistent API errors.</summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException validation)
        {
            await WriteAsync(context, HttpStatusCode.BadRequest, "validation_failed",
                validation.Errors.Select(e => e.ErrorMessage).ToArray());
        }
        catch (AuthenticationFailedException auth)
        {
            await WriteAsync(context, HttpStatusCode.Unauthorized, "invalid_credentials", new[] { auth.Message });
        }
        catch (DomainException domain)
        {
            await WriteAsync(context, HttpStatusCode.BadRequest, "domain_rule_violated", new[] { domain.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            // Details only outside production, so a demo deploy is debuggable without leaking internals.
            var message = _environment.IsDevelopment() ? ex.Message : "Something went wrong.";
            await WriteAsync(context, HttpStatusCode.InternalServerError, "server_error", new[] { message });
        }
    }

    private static async Task WriteAsync(HttpContext context, HttpStatusCode status, string code, string[] messages)
    {
        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { code, messages }));
    }
}
