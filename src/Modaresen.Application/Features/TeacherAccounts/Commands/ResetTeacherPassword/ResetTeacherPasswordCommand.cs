using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.ResetTeacherPassword;

public record ResetTeacherPasswordCommand(string Token, string Password) : IRequest<bool>, IBaseRequest;
