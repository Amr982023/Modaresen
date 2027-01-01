using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Commands.RegisterStudent;

public record RegisterStudentCommand(string Email, string DisplayName, string Password) : IRequest<RegisterStudentResult>, IBaseRequest;
