using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Commands.ResetStudentPassword;

public record ResetStudentPasswordCommand(string Token, string Password) : IRequest<bool>, IBaseRequest;
