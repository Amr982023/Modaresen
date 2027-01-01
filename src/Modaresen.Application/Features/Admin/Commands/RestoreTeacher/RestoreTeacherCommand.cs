using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.RestoreTeacher;

public record RestoreTeacherCommand(Guid Id, string AdminEmail) : IRequest<Unit>, IBaseRequest;
