using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;
using Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;
using Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/contact-requests")]
[EnableRateLimiting("public-write")]
public class ContactRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContactRequestsController(IMediator mediator) => _mediator = mediator;

    public record CreateRequest(
        string TeacherSlug,
        Guid StudentUserId,
        string StudentName,
        int SubjectId,
        int GradeId,
        int AreaId,
        int Mode);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequest body, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateContactRequestCommand(
                body.TeacherSlug,
                body.StudentUserId,
                body.StudentName,
                body.SubjectId,
                body.GradeId,
                body.AreaId,
                (Domain.Enums.SessionMode)body.Mode),
            cancellationToken);

        return CreatedAtAction(nameof(Create), new { id }, new { id });
    }

    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id, [FromBody] Guid teacherUserId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new AcceptContactRequestCommand(id, teacherUserId), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id, [FromBody] Guid studentUserId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new ConfirmInteractionCommand(id, studentUserId), cancellationToken);
        return NoContent();
    }
}
