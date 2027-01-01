using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.TeacherLogin;

public class TeacherLoginCommandHandler : IRequestHandler<TeacherLoginCommand, TeacherLoginResult>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IPasswordHasher _passwordHasher;

	private readonly IJwtTokenService _jwtTokenService;

	public TeacherLoginCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
	{
		_unitOfWork = unitOfWork;
		_passwordHasher = passwordHasher;
		_jwtTokenService = jwtTokenService;
	}

	public async Task<TeacherLoginResult> Handle(TeacherLoginCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByEmailAsync(request.Email, cancellationToken);
		if (account == null || !account.IsActive || !_passwordHasher.Verify(request.Password, account.PasswordHash))
		{
			throw new AuthenticationFailedException();
		}
		Teacher teacher = (await _unitOfWork.Teachers.GetByIdAsync(account.TeacherId, cancellationToken)) ?? throw new AuthenticationFailedException();
		account.RecordLogin();
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		JwtToken jwtToken = _jwtTokenService.CreateAccessToken(account.Id, account.Email, new string[1] { "Teacher" });
		return new TeacherLoginResult(jwtToken.Value, jwtToken.ExpiresAt, teacher.Id, teacher.PublicationStatus.ToString(), teacher.RejectionReason);
	}
}
