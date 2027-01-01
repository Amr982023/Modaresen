using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Commands.StudentLogin;

public record StudentLoginCommand(string Email, string Password) : IRequest<StudentLoginResult>, IBaseRequest;
