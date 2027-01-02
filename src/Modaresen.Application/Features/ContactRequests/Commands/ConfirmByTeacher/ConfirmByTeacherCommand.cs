using System;
using MediatR;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmByTeacher;

/// <summary>The teacher marks the lesson as done. The request is only complete once the student does too.</summary>
public record ConfirmByTeacherCommand(Guid ContactRequestId, Guid TeacherAccountId) : IRequest<bool>, IBaseRequest;
