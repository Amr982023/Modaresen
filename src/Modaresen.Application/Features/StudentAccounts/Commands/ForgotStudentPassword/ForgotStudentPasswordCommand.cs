using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Commands.ForgotStudentPassword;

/// <summary>Always answers the same way, so the endpoint cannot be used to find out who has an account.</summary>
public record ForgotStudentPasswordCommand(string Email) : IRequest<bool>, IBaseRequest;
