using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Features.StudentAccounts.Commands;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.ResendTeacherVerification;

public class ResendTeacherVerificationCommandHandler : IRequestHandler<ResendTeacherVerificationCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailVerificationTokens _tokens;

	private readonly IEmailSender _email;

	public ResendTeacherVerificationCommandHandler(IUnitOfWork unitOfWork, IEmailVerificationTokens tokens, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_tokens = tokens;
		_email = email;
	}

	public async Task<bool> Handle(ResendTeacherVerificationCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.TeacherAccountId, cancellationToken)) ?? throw new DomainException("الحساب مش موجود");
		if (account.EmailVerified)
		{
			return true;
		}
		if (!_email.IsConfigured)
		{
			throw new DomainException("خدمة البريد مش متظبطة على السيرفر");
		}
		Teacher teacher = await _unitOfWork.Teachers.GetByIdAsync(account.TeacherId, cancellationToken);
		string token = _tokens.Create(account.Id, account.Email, TimeSpan.FromDays(2.0));
		await _email.SendAsync(account.Email, "أكد بريدك على مدرسين بورسعيد", EmailTemplates.Verify(teacher?.Name ?? "مدرس", token), cancellationToken);
		return true;
	}
}
