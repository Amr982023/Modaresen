using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;
using Modaresen.Application.Features.ContactRequests.Commands.ConfirmByTeacher;
using Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;
using Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;
using Modaresen.Application.Features.ContactRequests.Queries.GetRequestStatus;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Enums;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/contact-requests")]
[EnableRateLimiting("public-write")]
public class ContactRequestsController : ControllerBase
{
	public record CreateRequest(string TeacherSlug, int SubjectId, int GradeId, int AreaId, int Mode);

	private readonly IMediator _mediator;

	public ContactRequestsController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpPost]
	[Authorize(Roles = "Student")]
	public async Task<IActionResult> Create([FromBody] CreateRequest body, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		Guid id = await ((ISender)_mediator).Send<Guid>((IRequest<Guid>)new CreateContactRequestCommand(body.TeacherSlug, result, body.SubjectId, body.GradeId, body.AreaId, (SessionMode)body.Mode), cancellationToken);
		return CreatedAtAction("Create", new { id }, new { id });
	}

	[HttpPost("{id:guid}/accept")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> Accept(Guid id, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		await ((ISender)_mediator).Send<bool>((IRequest<bool>)new AcceptContactRequestCommand(id, result), cancellationToken);
		return NoContent();
	}

	[HttpGet("{id:guid}/status")]
	public async Task<IActionResult> Status(Guid id, CancellationToken cancellationToken)
	{
		ContactRequestStatusRow contactRequestStatusRow = await ((ISender)_mediator).Send<ContactRequestStatusRow>((IRequest<ContactRequestStatusRow>)(object)new GetRequestStatusQuery(id), cancellationToken);
		IActionResult result;
		if ((object)contactRequestStatusRow != null)
		{
			IActionResult actionResult = Ok(contactRequestStatusRow);
			result = actionResult;
		}
		else
		{
			IActionResult actionResult = NotFound();
			result = actionResult;
		}
		return result;
	}

	[HttpPost("{id:guid}/confirm")]
	[Authorize(Roles = "Student")]
	public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		await ((ISender)_mediator).Send<bool>((IRequest<bool>)new ConfirmInteractionCommand(id, result), cancellationToken);
		return NoContent();
	}

	/// <summary>The teacher's side of "the lesson happened". Both sides must confirm before a review opens.</summary>
	[HttpPost("{id:guid}/teacher-confirm")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> TeacherConfirm(Guid id, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		await ((ISender)_mediator).Send<bool>((IRequest<bool>)new ConfirmByTeacherCommand(id, result), cancellationToken);
		return NoContent();
	}
}
