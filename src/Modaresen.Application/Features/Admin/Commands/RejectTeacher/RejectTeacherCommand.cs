using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.RejectTeacher;

public record RejectTeacherCommand(Guid Id, string Reason, string AdminEmail) : IRequest<Unit>, IBaseRequest;
