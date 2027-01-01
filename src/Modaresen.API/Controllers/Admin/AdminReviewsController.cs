using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Features.Admin.Queries;
using Modaresen.Application.Features.Admin.Reviews;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/reviews")]
public class AdminReviewsController : AdminControllerBase
{
    private readonly IMediator _mediator;

    public AdminReviewsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await _mediator.Send(new GetAdminReviewsQuery(q, page, pageSize), cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteReviewCommand(id, AdminEmail), cancellationToken);
        return NoContent();
    }
}
