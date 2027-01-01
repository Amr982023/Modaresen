using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.TeacherAccounts.Commands.AddTeacherVideo;
using Modaresen.Application.Features.TeacherAccounts.Commands.RemoveTeacherVideo;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/teacher-accounts/videos")]
public class TeacherVideosController : ControllerBase
{
	public record AddVideoRequest(string Url, string? Title);

	private readonly IMediator _mediator;

	public TeacherVideosController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpPost]
	[Authorize(Roles = "Teacher")]
	[EnableRateLimiting("public-write")]
	public async Task<IActionResult> Add([FromBody] AddVideoRequest request, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		return Ok(new
		{
			videoId = await ((ISender)_mediator).Send<string>((IRequest<string>)(object)new AddTeacherVideoCommand(result, request.Url, request.Title), cancellationToken)
		});
	}

	[HttpDelete("{id:guid}")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new RemoveTeacherVideoCommand(id, result, null), cancellationToken);
		return NoContent();
	}
}
