using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.AdminLogin;

public class AdminLoginCommandHandler : IRequestHandler<AdminLoginCommand, AdminLoginResult>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IPasswordHasher _passwordHasher;

	private readonly IJwtTokenService _jwtTokenService;

	public AdminLoginCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
	{
		_unitOfWork = unitOfWork;
		_passwordHasher = passwordHasher;
		_jwtTokenService = jwtTokenService;
	}

	public async Task<AdminLoginResult> Handle(AdminLoginCommand request, CancellationToken cancellationToken)
	{
		AdminUser user = await _unitOfWork.Admins.GetByEmailAsync(request.Email, cancellationToken);
		if (user == null || !user.IsActive || !_passwordHasher.Verify(request.Password, user.PasswordHash))
		{
			throw new AuthenticationFailedException();
		}
		user.RecordLogin();
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		JwtToken jwtToken = _jwtTokenService.CreateAccessToken(user.Id, user.Email, new string[1] { "Admin" });
		return new AdminLoginResult(jwtToken.Value, jwtToken.ExpiresAt, user.DisplayName, user.Email);
	}
}
