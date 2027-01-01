using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.Admin.Commands.AdminCloseRequest;
using Modaresen.Application.Features.Admin.Queries.GetAdminRequests;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/contact-requests")]
public class AdminRequestsController : AdminControllerBase
{
	private readonly IMediator _mediator;

	public AdminRequestsController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet]
	public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Ok(await ((ISender)_mediator).Send<PagedResult<AdminRequestRowDto>>((IRequest<PagedResult<AdminRequestRowDto>>)(object)new GetAdminRequestsQuery(status, q, page, pageSize), cancellationToken));
	}

	[HttpPost("{id:guid}/close")]
	public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new AdminCloseRequestCommand(id, base.AdminEmail), cancellationToken);
		return NoContent();
	}
}
