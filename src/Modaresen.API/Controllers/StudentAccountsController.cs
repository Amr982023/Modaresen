using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.StudentAccounts.Commands.RegisterStudent;
using Modaresen.Application.Features.StudentAccounts.Commands.ResendStudentVerification;
using Modaresen.Application.Features.StudentAccounts.Commands.StudentLogin;
using Modaresen.Application.Features.StudentAccounts.Commands.VerifyStudentEmail;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/student-accounts")]
public class StudentAccountsController : ControllerBase
{
	public record RegisterRequest(string Email, string DisplayName, string Password);

	public record LoginRequest(string Email, string Password);

	public record VerifyRequest(string Token);

	private readonly IMediator _mediator;

	public StudentAccountsController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpPost("register")]
	[AllowAnonymous]
	[EnableRateLimiting("public-write")]
	public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<RegisterStudentResult>((IRequest<RegisterStudentResult>)(object)new RegisterStudentCommand(request.Email, request.DisplayName, request.Password), cancellationToken));
	}

	[HttpPost("login")]
	[AllowAnonymous]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<StudentLoginResult>((IRequest<StudentLoginResult>)(object)new StudentLoginCommand(request.Email, request.Password), cancellationToken));
	}

	[HttpPost("verify")]
	[AllowAnonymous]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> Verify([FromBody] VerifyRequest request, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<bool>((IRequest<bool>)new VerifyStudentEmailCommand(request.Token), cancellationToken);
		return Ok(new
		{
			verified = true
		});
	}

	[HttpPost("resend-verification")]
	[Authorize(Roles = "Student")]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> Resend(CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		await ((ISender)_mediator).Send<bool>((IRequest<bool>)new ResendStudentVerificationCommand(result), cancellationToken);
		return Ok(new
		{
			sent = true
		});
	}
}
