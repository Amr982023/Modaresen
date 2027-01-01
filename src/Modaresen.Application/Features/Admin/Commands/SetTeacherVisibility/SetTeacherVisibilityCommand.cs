using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.SetTeacherVisibility;

public record SetTeacherVisibilityCommand(Guid Id, bool Active, string AdminEmail) : IRequest<Unit>, IBaseRequest;
