using System;
using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Commands.ChangeStudentPassword;

public record ChangeStudentPasswordCommand(Guid StudentAccountId, string CurrentPassword, string NewPassword) : IRequest<bool>, IBaseRequest;
