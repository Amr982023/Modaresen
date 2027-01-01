using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.ApproveTeacher;

public record ApproveTeacherCommand(Guid Id, string AdminEmail) : IRequest<Unit>, IBaseRequest;
