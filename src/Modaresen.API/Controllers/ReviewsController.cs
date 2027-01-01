using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.Reviews.Commands.CreateReview;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/reviews")]
[EnableRateLimiting("public-write")]
public class ReviewsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReviewsController(IMediator mediator) => _mediator = mediator;

    public record CreateReviewRequest(Guid ContactRequestId, Guid StudentUserId, int Score, string Text);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest body, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateReviewCommand(body.ContactRequestId, body.StudentUserId, body.Score, body.Text),
            cancellationToken);

        return CreatedAtAction(nameof(Create), new { id }, new { id });
    }
}
