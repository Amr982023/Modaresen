using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.StudentAccounts.Commands.RegisterStudent;

public class RegisterStudentCommandHandler : IRequestHandler<RegisterStudentCommand, RegisterStudentResult>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IPasswordHasher _passwordHasher;

	private readonly IJwtTokenService _jwtTokenService;

	private readonly IEmailVerificationTokens _verificationTokens;

	private readonly IEmailSender _email;

	public RegisterStudentCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService, IEmailVerificationTokens verificationTokens, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_passwordHasher = passwordHasher;
		_jwtTokenService = jwtTokenService;
		_verificationTokens = verificationTokens;
		_email = email;
	}

	public async Task<RegisterStudentResult> Handle(RegisterStudentCommand request, CancellationToken cancellationToken)
	{
		if (await _unitOfWork.StudentAccounts.GetByEmailAsync(request.Email, cancellationToken) != null)
		{
			throw new DomainException("البريد ده مسجل بالفعل، سج\u0651ل الدخول بدل ما تعمل حساب جديد");
		}
		StudentAccount account = StudentAccount.Create(request.Email, request.DisplayName, _passwordHasher.Hash(request.Password));
		await _unitOfWork.StudentAccounts.AddAsync(account, cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		if (_email.IsConfigured)
		{
			string token = _verificationTokens.Create(account.Id, account.Email, TimeSpan.FromDays(2.0));
			await _email.SendAsync(account.Email, "أكد بريدك على مدرسين بورسعيد", EmailTemplates.Verify(account.DisplayName, token), cancellationToken);
		}
		JwtToken jwtToken = _jwtTokenService.CreateAccessToken(account.Id, account.DisplayName, new string[1] { "Student" });
		return new RegisterStudentResult(account.Id, account.DisplayName, jwtToken.Value, jwtToken.ExpiresAt);
	}
}
