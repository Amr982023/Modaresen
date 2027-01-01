using FluentValidation;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Application.Features.Admin.Auth;

public record AdminLoginResult(string Token, DateTimeOffset ExpiresAt, string DisplayName, string Email);

public record AdminLoginCommand(string Email, string Password) : IRequest<AdminLoginResult>;

public class AdminLoginCommandHandler : IRequestHandler<AdminLoginCommand, AdminLoginResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AdminLoginCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AdminLoginResult> Handle(AdminLoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Admins.GetByEmailAsync(request.Email, cancellationToken);

        // Same answer for "no such account" and "wrong password", so the form cannot be used to probe emails.
        if (user is null || !user.IsActive || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new AuthenticationFailedException();

        user.RecordLogin();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenService.CreateAccessToken(user.Id, user.Email, new[] { "Admin" });
        return new AdminLoginResult(token.Value, token.ExpiresAt, user.DisplayName, user.Email);
    }
}

public class AdminLoginCommandValidator : AbstractValidator<AdminLoginCommand>
{
    public AdminLoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}
