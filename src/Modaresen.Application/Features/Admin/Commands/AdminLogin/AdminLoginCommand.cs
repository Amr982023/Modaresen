using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.AdminLogin;

public record AdminLoginCommand(string Email, string Password) : IRequest<AdminLoginResult>, IBaseRequest;
