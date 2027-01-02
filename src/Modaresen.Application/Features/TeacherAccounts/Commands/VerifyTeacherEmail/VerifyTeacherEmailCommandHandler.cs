using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.VerifyTeacherEmail;

public class VerifyTeacherEmailCommandHandler : IRequestHandler<VerifyTeacherEmailCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailVerificationTokens _tokens;

	public VerifyTeacherEmailCommandHandler(IUnitOfWork unitOfWork, IEmailVerificationTokens tokens)
	{
		_unitOfWork = unitOfWork;
		_tokens = tokens;
	}

	public async Task<bool> Handle(VerifyTeacherEmailCommand request, CancellationToken cancellationToken)
	{
		string email;
		Guid id = _tokens.Validate(request.Token, out email) ?? throw new DomainException("الرابط غير صالح أو انتهت صلاحيته، اطلب رابط جديد");
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(id, cancellationToken)) ?? throw new DomainException("الحساب مش موجود");
		if (!string.Equals(account.Email, email, StringComparison.OrdinalIgnoreCase))
		{
			throw new DomainException("الرابط مش بيخص الحساب ده");
		}
		account.MarkEmailVerified();
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return true;
	}
}
