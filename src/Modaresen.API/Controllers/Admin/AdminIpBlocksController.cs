using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Features.Admin.IpBlocks;
using Modaresen.Application.Features.Admin.Queries;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/blocked-ips")]
public class AdminIpBlocksController : AdminControllerBase
{
    private readonly IMediator _mediator;

    public AdminIpBlocksController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await _mediator.Send(new GetAdminBlockedIpsQuery(), cancellationToken));

    public record BlockRequest(string IpAddress, string? Reason);

    [HttpPost]
    public async Task<IActionResult> Block([FromBody] BlockRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new BlockIpCommand(request.IpAddress, request.Reason ?? string.Empty, AdminEmail), cancellationToken);
        return Ok(new { id });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Unblock(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UnblockIpCommand(id, AdminEmail), cancellationToken);
        return NoContent();
    }
}
