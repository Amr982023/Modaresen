using MediatR;

namespace Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;

public record AcceptContactRequestCommand(Guid ContactRequestId, Guid TeacherUserId) : IRequest<bool>;
