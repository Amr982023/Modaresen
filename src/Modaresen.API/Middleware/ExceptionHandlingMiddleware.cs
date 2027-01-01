using System;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Common;

namespace Modaresen.API.Middleware;

public class ExceptionHandlingMiddleware
{
	private readonly RequestDelegate _next;

	private readonly ILogger<ExceptionHandlingMiddleware> _logger;

	private readonly IWebHostEnvironment _environment;

	public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IWebHostEnvironment environment)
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
		catch (ValidationException ex)
		{
			string[] messages = ex.Errors.Select(e => e.ErrorMessage).ToArray();
			await WriteAsync(context, HttpStatusCode.BadRequest, "validation_failed", messages);
		}
		catch (AuthenticationFailedException ex)
		{
			await WriteAsync(context, HttpStatusCode.Unauthorized, "invalid_credentials", new string[1] { ex.Message });
		}
		catch (DbUpdateConcurrencyException)
		{
			await WriteAsync(context, HttpStatusCode.Conflict, "concurrent_update", new string[1] { "حصل تحديث متزامن على نفس البيانات، جرّب تاني" });
		}
		catch (ForbiddenException ex2)
		{
			await WriteAsync(context, HttpStatusCode.Forbidden, "forbidden", new string[1] { ex2.Message });
		}
		catch (DomainException ex3)
		{
			await WriteAsync(context, HttpStatusCode.BadRequest, "domain_rule_violated", new string[1] { ex3.Message });
		}
		catch (Exception ex4)
		{
			_logger.LogError(ex4, "Unhandled exception");
			string text = (_environment.IsDevelopment() ? ex4.Message : "Something went wrong.");
			await WriteAsync(context, HttpStatusCode.InternalServerError, "server_error", new string[1] { text });
		}
	}

	private static async Task WriteAsync(HttpContext context, HttpStatusCode status, string code, string[] messages)
	{
		context.Response.StatusCode = (int)status;
		context.Response.ContentType = "application/json";
		await context.Response.WriteAsync(JsonSerializer.Serialize(new { code, messages }));
	}
}
