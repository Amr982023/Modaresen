using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.ApplyFee;

public record ApplyFeeCommand(string Period, decimal Amount, DateTimeOffset? DueAt, string AdminEmail) : IRequest<ApplyFeeResult>, IBaseRequest;
