using System;
using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Commands.ResendStudentVerification;

public record ResendStudentVerificationCommand(Guid StudentAccountId) : IRequest<bool>, IBaseRequest;
