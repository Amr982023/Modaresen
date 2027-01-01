using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.Admin.Queries;
using Modaresen.Application.Features.Admin.Teachers;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/teachers")]
public class AdminTeachersController : AdminControllerBase
{
    private readonly IMediator _mediator;

    public AdminTeachersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? q,
        [FromQuery] string? status,
        [FromQuery] bool? verified,
        [FromQuery] string? feeStatus,
        [FromQuery] string? period,
        [FromQuery] string sort = "newest",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var filter = new AdminTeacherFilter(q, status, verified, feeStatus, period, sort, page, pageSize);
        return Ok(await _mediator.Send(new GetAdminTeachersQuery(filter), cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var teacher = await _mediator.Send(new GetAdminTeacherQuery(id), cancellationToken);
        return teacher is null ? NotFound() : Ok(teacher);
    }

    public record CreateRequest(
        string Name,
        string? Headline,
        string? Bio,
        int YearsExperience,
        bool AvailableNow,
        int HomeAreaId,
        string? Slug,
        string? PhotoUrl);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateTeacherCommand(
            request.Name,
            request.Headline ?? string.Empty,
            request.Bio ?? string.Empty,
            request.YearsExperience,
            request.AvailableNow,
            request.HomeAreaId,
            request.Slug,
            request.PhotoUrl,
            AdminEmail), cancellationToken);

        return Ok(result);
    }

    public record UpdateRequest(
        string Name,
        string? Headline,
        string? Bio,
        int YearsExperience,
        bool AvailableNow,
        int HomeAreaId);

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateTeacherCommand(
            id,
            request.Name,
            request.Headline ?? string.Empty,
            request.Bio ?? string.Empty,
            request.YearsExperience,
            request.AvailableNow,
            request.HomeAreaId,
            AdminEmail), cancellationToken);

        return NoContent();
    }

    public record VisibilityRequest(bool Active);

    [HttpPost("{id:guid}/visibility")]
    public async Task<IActionResult> SetVisibility(Guid id, [FromBody] VisibilityRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new SetTeacherVisibilityCommand(id, request.Active, AdminEmail), cancellationToken);
        return NoContent();
    }

    public record VerificationRequest(bool Verified, string? Detail);

    [HttpPost("{id:guid}/verification")]
    public async Task<IActionResult> SetVerification(Guid id, [FromBody] VerificationRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new SetTeacherVerificationCommand(id, request.Verified, request.Detail, AdminEmail), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteTeacherCommand(id, AdminEmail), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/restore")]
    public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new RestoreTeacherCommand(id, AdminEmail), cancellationToken);
        return NoContent();
    }
}
