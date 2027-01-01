using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.Admin.Commands.DeleteReview;
using Modaresen.Application.Features.Admin.Queries.GetAdminReviews;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/reviews")]
public class AdminReviewsController : AdminControllerBase
{
	private readonly IMediator _mediator;

	public AdminReviewsController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet]
	public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Ok(await ((ISender)_mediator).Send<PagedResult<AdminReviewRowDto>>((IRequest<PagedResult<AdminReviewRowDto>>)(object)new GetAdminReviewsQuery(q, page, pageSize), cancellationToken));
	}

	[HttpDelete("{id:guid}")]
	public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new DeleteReviewCommand(id, base.AdminEmail), cancellationToken);
		return NoContent();
	}
}
