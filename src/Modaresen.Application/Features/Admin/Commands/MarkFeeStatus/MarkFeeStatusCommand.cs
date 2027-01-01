using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.MarkFeeStatus;

public record MarkFeeStatusCommand(Guid FeeId, string Status, string AdminEmail) : IRequest<Unit>, IBaseRequest;
