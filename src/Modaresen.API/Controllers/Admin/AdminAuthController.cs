using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.Admin.Auth;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/auth")]
public class AdminAuthController : AdminControllerBase
{
    private readonly IMediator _mediator;

    public AdminAuthController(IMediator mediator) => _mediator = mediator;

    public record LoginRequest(string Email, string Password);

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new AdminLoginCommand(request.Email, request.Password), cancellationToken);
        return Ok(result);
    }

    [HttpGet("me")]
    public IActionResult Me() => Ok(new { email = AdminEmail, role = "Admin" });
}
