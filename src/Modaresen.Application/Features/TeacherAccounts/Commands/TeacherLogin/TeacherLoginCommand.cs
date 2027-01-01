using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.TeacherLogin;

public record TeacherLoginCommand(string Email, string Password) : IRequest<TeacherLoginResult>, IBaseRequest;
