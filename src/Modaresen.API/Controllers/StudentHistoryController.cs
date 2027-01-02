using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Features.StudentAccounts.Commands.UpdateStudentProfile;
using Modaresen.Application.Features.StudentAccounts.Queries.GetStudentHistory;
using Modaresen.Application.Features.StudentAccounts.Queries.GetStudentRequestDetail;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/student-accounts/me")]
[Authorize(Roles = "Student")]
public class StudentHistoryController : ControllerBase
{
	private readonly IMediator _mediator;

	public StudentHistoryController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet]
	public async Task<IActionResult> Me(CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		StudentHistoryDto studentHistoryDto = await ((ISender)_mediator).Send<StudentHistoryDto>((IRequest<StudentHistoryDto>)(object)new GetStudentHistoryQuery(result), cancellationToken);
		IActionResult result2;
		if ((object)studentHistoryDto != null)
		{
			IActionResult actionResult = Ok(studentHistoryDto);
			result2 = actionResult;
		}
		else
		{
			IActionResult actionResult = NotFound();
			result2 = actionResult;
		}
		return result2;
	}

	public record UpdateMeRequest(string DisplayName);

	[HttpPut]
	public async Task<IActionResult> UpdateMe([FromBody] UpdateMeRequest request, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		await _mediator.Send(new UpdateStudentProfileCommand(result, request.DisplayName), cancellationToken);
		return NoContent();
	}

	[HttpGet("requests/{id:guid}")]
	public async Task<IActionResult> RequestDetail(Guid id, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		var detail = await _mediator.Send(new GetStudentRequestDetailQuery(result, id), cancellationToken);
		return detail is null ? NotFound() : Ok(detail);
	}
}
