using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Features.Admin.ContactRequests;
using Modaresen.Application.Features.Admin.Queries;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/contact-requests")]
public class AdminRequestsController : AdminControllerBase
{
    private readonly IMediator _mediator;

    public AdminRequestsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? status,
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await _mediator.Send(new GetAdminRequestsQuery(status, q, page, pageSize), cancellationToken));

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new AdminCloseRequestCommand(id, AdminEmail), cancellationToken);
        return NoContent();
    }
}
