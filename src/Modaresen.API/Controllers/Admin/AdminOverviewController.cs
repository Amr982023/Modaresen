using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.Admin.Queries.GetAdminAudit;
using Modaresen.Application.Features.Admin.Queries.GetAdminLookups;
using Modaresen.Application.Features.Admin.Queries.GetAdminOverview;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin")]
public class AdminOverviewController : AdminControllerBase
{
	private readonly IMediator _mediator;

	public AdminOverviewController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet("overview")]
	public async Task<IActionResult> Overview(CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<AdminOverviewDto>((IRequest<AdminOverviewDto>)(object)new GetAdminOverviewQuery(), cancellationToken));
	}

	[HttpGet("lookups")]
	public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<AdminLookupsDto>((IRequest<AdminLookupsDto>)(object)new GetAdminLookupsQuery(), cancellationToken));
	}

	[HttpGet("audit")]
	public async Task<IActionResult> Audit([FromQuery] int take = 50, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Ok(await ((ISender)_mediator).Send<IReadOnlyList<AdminAuditRowDto>>((IRequest<IReadOnlyList<AdminAuditRowDto>>)(object)new GetAdminAuditQuery(take), cancellationToken));
	}
}
