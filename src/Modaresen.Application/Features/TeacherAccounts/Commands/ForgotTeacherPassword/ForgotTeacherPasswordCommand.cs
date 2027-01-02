using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.ForgotTeacherPassword;

/// <summary>Answers the same way whether or not the address has an account.</summary>
public record ForgotTeacherPasswordCommand(string Email) : IRequest<bool>, IBaseRequest;
