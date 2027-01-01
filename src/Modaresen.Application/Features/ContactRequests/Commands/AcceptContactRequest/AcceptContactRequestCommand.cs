using System;
using MediatR;

namespace Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;

public record AcceptContactRequestCommand(Guid ContactRequestId, Guid TeacherAccountId) : IRequest<bool>, IBaseRequest;
