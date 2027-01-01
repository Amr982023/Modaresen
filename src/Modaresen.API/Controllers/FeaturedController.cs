using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Features.Featured.Commands.RequestFeaturedSubscription;
using Modaresen.Application.Features.Featured.Queries.GetFeaturedPlans;
using Modaresen.Application.Features.Featured.Queries.GetMyFeaturedSubscription;

namespace Modaresen.API.Controllers;

/// <summary>
/// The teacher's side of the paid package. While Features:Featured:Enabled is off the plans
/// list comes back empty and asking to subscribe is refused, so nothing is charged or shown.
/// </summary>
[ApiController]
[Route("api/featured")]
public class FeaturedController : ControllerBase
{
	public record SubscribeRequest(Guid PlanId, string PaymentReference);

	private readonly IMediator _mediator;
	private readonly IFeatureFlags _flags;

	public FeaturedController(IMediator mediator, IFeatureFlags flags)
	{
		_mediator = mediator;
		_flags = flags;
	}

	private Guid? CurrentAccountId()
	{
		if (Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var parsed))
		{
			return parsed;
		}
		return null;
	}

	[HttpGet("plans")]
	[AllowAnonymous]
	public async Task<IActionResult> Plans(CancellationToken cancellationToken)
	{
		if (!_flags.FeaturedEnabled)
		{
			return Ok(Array.Empty<object>());
		}
		return Ok(await _mediator.Send(new GetFeaturedPlansQuery(), cancellationToken));
	}

	[HttpGet("me")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> Mine(CancellationToken cancellationToken)
	{
		Guid? accountId = CurrentAccountId();
		if (!accountId.HasValue)
		{
			return Unauthorized();
		}
		return Ok(await _mediator.Send(new GetMyFeaturedSubscriptionQuery(accountId.Value), cancellationToken));
	}

	[HttpPost("subscribe")]
	[Authorize(Roles = "Teacher")]
	[EnableRateLimiting("public-write")]
	public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest request, CancellationToken cancellationToken)
	{
		Guid? accountId = CurrentAccountId();
		if (!accountId.HasValue)
		{
			return Unauthorized();
		}
		Guid id = await _mediator.Send(new RequestFeaturedSubscriptionCommand(accountId.Value, request.PlanId, request.PaymentReference ?? string.Empty), cancellationToken);
		return Ok(new { id });
	}
}
