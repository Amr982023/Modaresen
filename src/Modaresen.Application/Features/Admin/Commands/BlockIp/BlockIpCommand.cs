using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.BlockIp;

public record BlockIpCommand(string IpAddress, string Reason, string AdminEmail) : IRequest<Guid>, IBaseRequest;
