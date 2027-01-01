using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Features.Admin.Fees;
using Modaresen.Application.Features.Admin.Queries;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/fees")]
public class AdminFeesController : AdminControllerBase
{
    private readonly IMediator _mediator;

    public AdminFeesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? period,
        [FromQuery] string? status,
        [FromQuery] string? q,
        CancellationToken cancellationToken = default) =>
        Ok(await _mediator.Send(new GetAdminFeesQuery(period, status, q), cancellationToken));

    [HttpGet("periods")]
    public async Task<IActionResult> Periods(CancellationToken cancellationToken) =>
        Ok(await _mediator.Send(new GetAdminFeePeriodsQuery(), cancellationToken));

    public record ApplyRequest(string Period, decimal Amount, DateTimeOffset? DueAt);

    /// <summary>Applies the fee to every teacher at once. Teachers already charged for the period are skipped.</summary>
    [HttpPost("apply")]
    public async Task<IActionResult> Apply([FromBody] ApplyRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ApplyFeeCommand(request.Period, request.Amount, request.DueAt, AdminEmail),
            cancellationToken);

        return Ok(result);
    }

    public record StatusRequest(string Status);

    [HttpPost("{id:guid}/status")]
    public async Task<IActionResult> SetStatus(Guid id, [FromBody] StatusRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new MarkFeeStatusCommand(id, request.Status, AdminEmail), cancellationToken);
        return NoContent();
    }
}
