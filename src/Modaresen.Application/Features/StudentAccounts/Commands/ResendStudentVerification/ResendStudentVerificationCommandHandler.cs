using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.StudentAccounts.Commands.ResendStudentVerification;

public class ResendStudentVerificationCommandHandler : IRequestHandler<ResendStudentVerificationCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailVerificationTokens _tokens;

	private readonly IEmailSender _email;

	public ResendStudentVerificationCommandHandler(IUnitOfWork unitOfWork, IEmailVerificationTokens tokens, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_tokens = tokens;
		_email = email;
	}

	public async Task<bool> Handle(ResendStudentVerificationCommand request, CancellationToken cancellationToken)
	{
		StudentAccount studentAccount = (await _unitOfWork.StudentAccounts.GetByIdAsync(request.StudentAccountId, cancellationToken)) ?? throw new DomainException("الحساب مش موجود");
		if (studentAccount.EmailVerified)
		{
			return true;
		}
		if (!_email.IsConfigured)
		{
			throw new DomainException("خدمة البريد مش متظبطة على السيرفر");
		}
		string token = _tokens.Create(studentAccount.Id, studentAccount.Email, TimeSpan.FromDays(2.0));
		await _email.SendAsync(studentAccount.Email, "أكد بريدك على مدرسين بورسعيد", EmailTemplates.Verify(studentAccount.DisplayName, token), cancellationToken);
		return true;
	}
}
