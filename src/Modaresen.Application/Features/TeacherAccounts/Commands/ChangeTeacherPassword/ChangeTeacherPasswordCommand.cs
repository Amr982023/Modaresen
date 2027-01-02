using System;
using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.ChangeTeacherPassword;

public record ChangeTeacherPasswordCommand(Guid TeacherAccountId, string CurrentPassword, string NewPassword) : IRequest<bool>, IBaseRequest;
