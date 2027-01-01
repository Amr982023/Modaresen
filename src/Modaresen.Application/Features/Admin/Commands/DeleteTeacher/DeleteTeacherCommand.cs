using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.DeleteTeacher;

public record DeleteTeacherCommand(Guid Id, string AdminEmail) : IRequest<Unit>, IBaseRequest;
