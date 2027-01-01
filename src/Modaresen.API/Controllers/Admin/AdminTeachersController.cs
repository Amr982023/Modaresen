using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.Admin.Commands.ApproveTeacher;
using Modaresen.Application.Features.Admin.Commands.CreateTeacher;
using Modaresen.Application.Features.Admin.Commands.DeleteTeacher;
using Modaresen.Application.Features.Admin.Commands.RejectTeacher;
using Modaresen.Application.Features.Admin.Commands.RestoreTeacher;
using Modaresen.Application.Features.Admin.Commands.SetTeacherVerification;
using Modaresen.Application.Features.Admin.Commands.SetTeacherVisibility;
using Modaresen.Application.Features.Admin.Commands.UpdateTeacher;
using Modaresen.Application.Features.Admin.Queries.GetAdminTeacher;
using Modaresen.Application.Features.Admin.Queries.GetAdminTeachers;
using Modaresen.Application.Features.TeacherAccounts.Commands.RemoveTeacherVideo;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/teachers")]
public class AdminTeachersController : AdminControllerBase
{
	public record CreateRequest(string Name, string? Headline, string? Bio, int YearsExperience, bool AvailableNow, int HomeAreaId, string? Slug, string? PhotoUrl);

	public record UpdateRequest(string Name, string? Headline, string? Bio, int YearsExperience, bool AvailableNow, int HomeAreaId);

	public record VisibilityRequest(bool Active);

	public record VerificationRequest(bool Verified, string? Detail);

	public record RejectRequest(string Reason);

	private readonly IMediator _mediator;

	public AdminTeachersController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet]
	public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string? status, [FromQuery] bool? verified, [FromQuery] string? feeStatus, [FromQuery] string? period, [FromQuery] string sort = "newest", [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default(CancellationToken))
	{
		AdminTeacherFilter filter = new AdminTeacherFilter(q, status, verified, feeStatus, period, sort, page, pageSize);
		return Ok(await ((ISender)_mediator).Send<PagedResult<AdminTeacherRowDto>>((IRequest<PagedResult<AdminTeacherRowDto>>)(object)new GetAdminTeachersQuery(filter), cancellationToken));
	}

	[HttpGet("{id:guid}")]
	public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
	{
		AdminTeacherDetailDto adminTeacherDetailDto = await ((ISender)_mediator).Send<AdminTeacherDetailDto>((IRequest<AdminTeacherDetailDto>)(object)new GetAdminTeacherQuery(id), cancellationToken);
		IActionResult result;
		if ((object)adminTeacherDetailDto != null)
		{
			IActionResult actionResult = Ok(adminTeacherDetailDto);
			result = actionResult;
		}
		else
		{
			IActionResult actionResult = NotFound();
			result = actionResult;
		}
		return result;
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] CreateRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<CreateTeacherResult>((IRequest<CreateTeacherResult>)(object)new CreateTeacherCommand(request.Name, request.Headline ?? string.Empty, request.Bio ?? string.Empty, request.YearsExperience, request.AvailableNow, request.HomeAreaId, request.Slug, request.PhotoUrl, base.AdminEmail), cancellationToken));
	}

	[HttpPut("{id:guid}")]
	public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRequest request, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new UpdateTeacherCommand(id, request.Name, request.Headline ?? string.Empty, request.Bio ?? string.Empty, request.YearsExperience, request.AvailableNow, request.HomeAreaId, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpPost("{id:guid}/visibility")]
	public async Task<IActionResult> SetVisibility(Guid id, [FromBody] VisibilityRequest request, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new SetTeacherVisibilityCommand(id, request.Active, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpPost("{id:guid}/verification")]
	public async Task<IActionResult> SetVerification(Guid id, [FromBody] VerificationRequest request, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new SetTeacherVerificationCommand(id, request.Verified, request.Detail, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpPost("{id:guid}/approve")]
	public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new ApproveTeacherCommand(id, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpPost("{id:guid}/reject")]
	public async Task<IActionResult> Reject(Guid id, [FromBody] RejectRequest request, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new RejectTeacherCommand(id, request.Reason, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpDelete("videos/{videoId:guid}")]
	public async Task<IActionResult> RemoveVideo(Guid videoId, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new RemoveTeacherVideoCommand(videoId, null, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpDelete("{id:guid}")]
	public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new DeleteTeacherCommand(id, base.AdminEmail), cancellationToken);
		return NoContent();
	}

	[HttpPost("{id:guid}/restore")]
	public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
	{
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new RestoreTeacherCommand(id, base.AdminEmail), cancellationToken);
		return NoContent();
	}
}
