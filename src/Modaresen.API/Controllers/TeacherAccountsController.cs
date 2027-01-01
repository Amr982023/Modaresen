using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.TeacherAccounts.Commands.RegisterTeacher;
using Modaresen.Application.Features.TeacherAccounts.Commands.TeacherLogin;
using Modaresen.Application.Features.TeacherAccounts.Commands.UpdateTeacherSettings;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/teacher-accounts")]
public class TeacherAccountsController : ControllerBase
{
	public record RegisterRequest(string Name, string Email, string Password, string Phone, string? Headline, int HomeAreaId, string? Bio);

	public record LoginRequest(string Email, string Password);

	public record UpdateTeacherSettingsRequest(string Phone, string PhoneVisibility);

	private readonly IMediator _mediator;

	public TeacherAccountsController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpPost("register")]
	[AllowAnonymous]
	[EnableRateLimiting("public-write")]
	public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<RegisterTeacherResult>((IRequest<RegisterTeacherResult>)(object)new RegisterTeacherCommand(request.Name, request.Email, request.Password, request.Phone, request.Headline ?? string.Empty, request.HomeAreaId, request.Bio), cancellationToken));
	}

	[HttpPost("login")]
	[AllowAnonymous]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<TeacherLoginResult>((IRequest<TeacherLoginResult>)(object)new TeacherLoginCommand(request.Email, request.Password), cancellationToken));
	}

	[HttpPut("settings")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> UpdateSettings([FromBody] UpdateTeacherSettingsRequest request, CancellationToken cancellationToken)
	{
		string input = base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		if (!Guid.TryParse(input, out var result))
		{
			return Unauthorized();
		}
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new UpdateTeacherSettingsCommand(result, request.Phone, request.PhoneVisibility), cancellationToken);
		return NoContent();
	}
}
