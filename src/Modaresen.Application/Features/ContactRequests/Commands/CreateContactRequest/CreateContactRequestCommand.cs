using System;
using MediatR;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;

public record CreateContactRequestCommand(string TeacherSlug, Guid StudentAccountId, int SubjectId, int GradeId, int AreaId, SessionMode Mode) : IRequest<Guid>, IBaseRequest;
