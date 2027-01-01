using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.AdminCloseRequest;

public record AdminCloseRequestCommand(Guid Id, string AdminEmail) : IRequest<Unit>, IBaseRequest;
