using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.StudentAccounts.Commands.VerifyStudentEmail;

public class VerifyStudentEmailCommandHandler : IRequestHandler<VerifyStudentEmailCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailVerificationTokens _tokens;

	public VerifyStudentEmailCommandHandler(IUnitOfWork unitOfWork, IEmailVerificationTokens tokens)
	{
		_unitOfWork = unitOfWork;
		_tokens = tokens;
	}

	public async Task<bool> Handle(VerifyStudentEmailCommand request, CancellationToken cancellationToken)
	{
		string email;
		Guid id = _tokens.Validate(request.Token, out email) ?? throw new DomainException("الرابط غير صالح أو انتهت صلاحيته، اطلب رابط جديد");
		StudentAccount obj = (await _unitOfWork.StudentAccounts.GetByIdAsync(id, cancellationToken)) ?? throw new DomainException("الحساب مش موجود");
		if (!string.Equals(obj.Email, email, StringComparison.OrdinalIgnoreCase))
		{
			throw new DomainException("الرابط مش بيخص الحساب ده");
		}
		obj.MarkEmailVerified();
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return true;
	}
}
