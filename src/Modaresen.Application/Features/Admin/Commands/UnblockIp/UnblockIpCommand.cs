using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.UnblockIp;

public record UnblockIpCommand(Guid Id, string AdminEmail) : IRequest<Unit>, IBaseRequest;
