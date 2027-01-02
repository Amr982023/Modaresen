using System;
using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.ResendTeacherVerification;

public record ResendTeacherVerificationCommand(Guid TeacherAccountId) : IRequest<bool>, IBaseRequest;
