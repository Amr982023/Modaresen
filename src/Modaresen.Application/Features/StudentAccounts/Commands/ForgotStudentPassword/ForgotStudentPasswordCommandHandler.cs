using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Features.StudentAccounts.Commands;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.StudentAccounts.Commands.ForgotStudentPassword;

public class ForgotStudentPasswordCommandHandler : IRequestHandler<ForgotStudentPasswordCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailVerificationTokens _tokens;

	private readonly IEmailSender _email;

	public ForgotStudentPasswordCommandHandler(IUnitOfWork unitOfWork, IEmailVerificationTokens tokens, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_tokens = tokens;
		_email = email;
	}

	public async Task<bool> Handle(ForgotStudentPasswordCommand request, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(request.Email))
		{
			return true;
		}
		StudentAccount account = await _unitOfWork.StudentAccounts.GetByEmailAsync(StudentAccount.NormalizeEmail(request.Email), cancellationToken);
		if (account == null || !account.IsActive || !_email.IsConfigured)
		{
			return true;
		}
		string token = _tokens.Create(account.Id, account.Email, TimeSpan.FromHours(1.0), "reset");
		await _email.SendAsync(account.Email, "تغيير كلمة السر على مدرسين بورسعيد", EmailTemplates.ResetPassword(account.DisplayName, token, "student"), cancellationToken);
		return true;
	}
}
