using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.Reviews.Commands.CreateReview;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/reviews")]
[EnableRateLimiting("public-write")]
public class ReviewsController : ControllerBase
{
	public record CreateReviewRequest(Guid ContactRequestId, int Score, string Text);

	private readonly IMediator _mediator;

	public ReviewsController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpPost]
	[Authorize(Roles = "Student")]
	public async Task<IActionResult> Create([FromBody] CreateReviewRequest body, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		Guid id = await ((ISender)_mediator).Send<Guid>((IRequest<Guid>)new CreateReviewCommand(body.ContactRequestId, result, body.Score, body.Text), cancellationToken);
		return CreatedAtAction("Create", new { id }, new { id });
	}
}
