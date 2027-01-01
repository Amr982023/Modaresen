using MediatR;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;

public record CreateContactRequestCommand(
    string TeacherSlug,
    Guid StudentUserId,
    string StudentName,
    int SubjectId,
    int GradeId,
    int AreaId,
    SessionMode Mode) : IRequest<Guid>;
