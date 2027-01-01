using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.Admin.Commands.ApplyFee;
using Modaresen.Application.Features.Admin.Commands.MarkFeeStatus;
using Modaresen.Application.Features.Admin.Queries.GetAdminFeePeriods;
using Modaresen.Application.Features.Admin.Queries.GetAdminFees;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/fees")]
public class AdminFeesController : AdminControllerBase
{
	public record ApplyRequest(string Period, decimal Amount, DateTimeOffset? DueAt);

	public record StatusRequest(string Status);

	private readonly IMediator _mediator;

	public AdminFeesController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet]
	public async Task<IActionResult> List([FromQuery] string? period, [FromQuery] string? status, [FromQuery] string? q, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Ok(await ((ISender)_mediator).Send<IReadOnlyList<AdminFeeRowDto>>((IRequest<IReadOnlyList<AdminFeeRowDto>>)(object)new GetAdminFeesQuery(period, status, q), cancellationToken));
	}

	[HttpGet("periods")]
	public async Task<IActionResult> Periods(CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<IReadOnlyList<AdminFeePeriodDto>>((IRequest<IReadOnlyList<AdminFeePeriodDto>>)(object)new GetAdminFeePeriodsQuery(), cancellationToken));
	}

	[HttpPost("apply")]
	public async Task<IActionResult> Apply([FromBody] ApplyRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<ApplyFeeResult>((IRequest<ApplyFeeResult>)(object)new ApplyFeeCommand(request.Period, request.Amount, request.DueAt, base.AdminEmail), cancellationToken));
	}

	[HttpPost("{id:guid}/status")]
	public async Task<IActionResult> SetStatus(Guid id, [FromBody] StatusRequest request, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new MarkFeeStatusCommand(id, request.Status, base.AdminEmail), cancellationToken);
		return NoContent();
	}
}
