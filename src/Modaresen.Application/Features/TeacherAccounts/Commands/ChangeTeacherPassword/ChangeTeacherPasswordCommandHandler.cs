using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.ChangeTeacherPassword;

public class ChangeTeacherPasswordCommandHandler : IRequestHandler<ChangeTeacherPasswordCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IPasswordHasher _passwordHasher;

	public ChangeTeacherPasswordCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
	{
		_unitOfWork = unitOfWork;
		_passwordHasher = passwordHasher;
	}

	public async Task<bool> Handle(ChangeTeacherPasswordCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.TeacherAccountId, cancellationToken)) ?? throw new DomainException("الحساب مش موجود");
		if (!_passwordHasher.Verify(request.CurrentPassword ?? string.Empty, account.PasswordHash))
		{
			throw new DomainException("كلمة السر الحالية غلط");
		}
		if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8)
		{
			throw new DomainException("كلمة السر الجديدة لازم تكون 8 حروف أو أرقام على الأقل");
		}
		account.ChangePassword(_passwordHasher.Hash(request.NewPassword));
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return true;
	}
}
