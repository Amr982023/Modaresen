using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.SetTeacherVerification;

public record SetTeacherVerificationCommand(Guid Id, bool Verified, string? Detail, string AdminEmail) : IRequest<Unit>, IBaseRequest;
