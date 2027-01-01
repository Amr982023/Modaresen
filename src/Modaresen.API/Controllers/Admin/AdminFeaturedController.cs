using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Features.Admin.Commands.ConfirmFeaturedSubscription;
using Modaresen.Application.Features.Admin.Commands.GrantFeaturedSubscription;
using Modaresen.Application.Features.Admin.Commands.SetFeaturedPlanActive;
using Modaresen.Application.Features.Admin.Commands.UpsertFeaturedPlan;
using Modaresen.Application.Features.Admin.Queries.GetAdminFeatured;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/featured")]
public class AdminFeaturedController : AdminControllerBase
{
	public record PlanRequest(string Name, decimal Price, int DurationDays, string? Grants, int SortOrder);

	public record ActiveRequest(bool Active);

	public record ConfirmRequest(bool Activate, string? Note);

	public record GrantRequest(Guid TeacherId, Guid PlanId, string? Note);

	private readonly IMediator _mediator;

	public AdminFeaturedController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet]
	public async Task<IActionResult> Get(CancellationToken cancellationToken)
	{
		return Ok(await _mediator.Send(new GetAdminFeaturedQuery(), cancellationToken));
	}

	[HttpPost("plans")]
	public async Task<IActionResult> UpsertPlan([FromBody] PlanRequest request, CancellationToken cancellationToken)
	{
		return Ok(new { id = await _mediator.Send(new UpsertFeaturedPlanCommand(null, request.Name, request.Price, request.DurationDays, request.Grants ?? string.Empty, request.SortOrder, base.AdminEmail), cancellationToken) });
	}

	[HttpPut("plans/{id:guid}")]
	public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] PlanRequest request, CancellationToken cancellationToken)
	{
		await _mediator.Send(new UpsertFeaturedPlanCommand(id, request.Name, request.Price, request.DurationDays, request.Grants ?? string.Empty, request.SortOrder, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpPost("plans/{id:guid}/active")]
	public async Task<IActionResult> SetPlanActive(Guid id, [FromBody] ActiveRequest request, CancellationToken cancellationToken)
	{
		await _mediator.Send(new SetFeaturedPlanActiveCommand(id, request.Active, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpPost("subscriptions/{id:guid}/confirm")]
	public async Task<IActionResult> Confirm(Guid id, [FromBody] ConfirmRequest request, CancellationToken cancellationToken)
	{
		await _mediator.Send(new ConfirmFeaturedSubscriptionCommand(id, request.Activate, request.Note ?? string.Empty, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpPost("subscriptions/grant")]
	public async Task<IActionResult> Grant([FromBody] GrantRequest request, CancellationToken cancellationToken)
	{
		return Ok(new { id = await _mediator.Send(new GrantFeaturedSubscriptionCommand(request.TeacherId, request.PlanId, request.Note ?? string.Empty, base.AdminEmail), cancellationToken) });
	}
}
