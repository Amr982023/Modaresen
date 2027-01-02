using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Features.StudentAccounts.Commands;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.ForgotTeacherPassword;

public class ForgotTeacherPasswordCommandHandler : IRequestHandler<ForgotTeacherPasswordCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailVerificationTokens _tokens;

	private readonly IEmailSender _email;

	public ForgotTeacherPasswordCommandHandler(IUnitOfWork unitOfWork, IEmailVerificationTokens tokens, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_tokens = tokens;
		_email = email;
	}

	public async Task<bool> Handle(ForgotTeacherPasswordCommand request, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(request.Email))
		{
			return true;
		}
		string email = request.Email.Trim().ToLowerInvariant();
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByEmailAsync(email, cancellationToken);
		if (account == null || !account.IsActive || !_email.IsConfigured)
		{
			return true;
		}
		Teacher teacher = await _unitOfWork.Teachers.GetByIdAsync(account.TeacherId, cancellationToken);
		string token = _tokens.Create(account.Id, account.Email, TimeSpan.FromHours(1.0), "reset");
		await _email.SendAsync(account.Email, "تغيير كلمة السر على مدرسين بورسعيد", EmailTemplates.ResetPassword(teacher?.Name ?? "مدرس", token, "teacher"), cancellationToken);
		return true;
	}
}
