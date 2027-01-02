using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.StudentAccounts.Commands.ResetStudentPassword;

public class ResetStudentPasswordCommandHandler : IRequestHandler<ResetStudentPasswordCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailVerificationTokens _tokens;

	private readonly IPasswordHasher _passwordHasher;

	public ResetStudentPasswordCommandHandler(IUnitOfWork unitOfWork, IEmailVerificationTokens tokens, IPasswordHasher passwordHasher)
	{
		_unitOfWork = unitOfWork;
		_tokens = tokens;
		_passwordHasher = passwordHasher;
	}

	public async Task<bool> Handle(ResetStudentPasswordCommand request, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
		{
			throw new DomainException("كلمة السر لازم تكون 8 حروف أو أرقام على الأقل");
		}
		string email;
		Guid id = _tokens.Validate(request.Token, out email, "reset") ?? throw new DomainException("الرابط غير صالح أو انتهت صلاحيته، اطلب رابط جديد");
		StudentAccount account = (await _unitOfWork.StudentAccounts.GetByIdAsync(id, cancellationToken)) ?? throw new DomainException("الحساب مش موجود");
		if (!string.Equals(account.Email, email, StringComparison.OrdinalIgnoreCase))
		{
			throw new DomainException("الرابط مش بيخص الحساب ده");
		}
		account.ChangePassword(_passwordHasher.Hash(request.Password));
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return true;
	}
}
