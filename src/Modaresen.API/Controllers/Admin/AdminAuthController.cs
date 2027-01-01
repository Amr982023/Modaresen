using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.Admin.Commands.AdminLogin;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/auth")]
public class AdminAuthController : AdminControllerBase
{
	public record LoginRequest(string Email, string Password);

	private readonly IMediator _mediator;

	public AdminAuthController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpPost("login")]
	[AllowAnonymous]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<AdminLoginResult>((IRequest<AdminLoginResult>)(object)new AdminLoginCommand(request.Email, request.Password), cancellationToken));
	}

	[HttpGet("me")]
	public IActionResult Me()
	{
		return Ok(new
		{
			email = base.AdminEmail,
			role = "Admin"
		});
	}
}
