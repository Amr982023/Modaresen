using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.StudentAccounts.Commands.StudentLogin;

public class StudentLoginCommandHandler : IRequestHandler<StudentLoginCommand, StudentLoginResult>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IPasswordHasher _passwordHasher;

	private readonly IJwtTokenService _jwtTokenService;

	public StudentLoginCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
	{
		_unitOfWork = unitOfWork;
		_passwordHasher = passwordHasher;
		_jwtTokenService = jwtTokenService;
	}

	public async Task<StudentLoginResult> Handle(StudentLoginCommand request, CancellationToken cancellationToken)
	{
		StudentAccount account = await _unitOfWork.StudentAccounts.GetByEmailAsync(request.Email, cancellationToken);
		if (account == null || !account.IsActive || !_passwordHasher.Verify(request.Password, account.PasswordHash))
		{
			throw new AuthenticationFailedException();
		}
		account.RecordLogin();
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		JwtToken jwtToken = _jwtTokenService.CreateAccessToken(account.Id, account.DisplayName, new string[1] { "Student" });
		return new StudentLoginResult(jwtToken.Value, jwtToken.ExpiresAt, account.Id, account.DisplayName);
	}
}
