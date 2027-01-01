using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Features.Admin.Queries;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin")]
public class AdminOverviewController : AdminControllerBase
{
    private readonly IMediator _mediator;

    public AdminOverviewController(IMediator mediator) => _mediator = mediator;

    [HttpGet("overview")]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken) =>
        Ok(await _mediator.Send(new GetAdminOverviewQuery(), cancellationToken));

    [HttpGet("lookups")]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken) =>
        Ok(await _mediator.Send(new GetAdminLookupsQuery(), cancellationToken));

    [HttpGet("audit")]
    public async Task<IActionResult> Audit([FromQuery] int take = 50, CancellationToken cancellationToken = default) =>
        Ok(await _mediator.Send(new GetAdminAuditQuery(take), cancellationToken));
}
