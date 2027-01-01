using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.Admin.Commands.BlockIp;
using Modaresen.Application.Features.Admin.Commands.UnblockIp;
using Modaresen.Application.Features.Admin.Queries.GetAdminBlockedIps;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/blocked-ips")]
public class AdminIpBlocksController : AdminControllerBase
{
	public record BlockRequest(string IpAddress, string? Reason);

	private readonly IMediator _mediator;

	public AdminIpBlocksController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet]
	public async Task<IActionResult> List(CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<IReadOnlyList<AdminBlockedIpDto>>((IRequest<IReadOnlyList<AdminBlockedIpDto>>)(object)new GetAdminBlockedIpsQuery(), cancellationToken));
	}

	[HttpPost]
	public async Task<IActionResult> Block([FromBody] BlockRequest request, CancellationToken cancellationToken)
	{
		return Ok(new
		{
			id = await ((ISender)_mediator).Send<Guid>((IRequest<Guid>)new BlockIpCommand(request.IpAddress, request.Reason ?? string.Empty, base.AdminEmail), cancellationToken)
		});
	}

	[HttpDelete("{id:guid}")]
	public async Task<IActionResult> Unblock(Guid id, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new UnblockIpCommand(id, base.AdminEmail), cancellationToken);
		return NoContent();
	}
}
