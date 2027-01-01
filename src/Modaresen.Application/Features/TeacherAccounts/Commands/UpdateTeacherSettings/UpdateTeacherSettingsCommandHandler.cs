using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.UpdateTeacherSettings;

public class UpdateTeacherSettingsCommandHandler : IRequestHandler<UpdateTeacherSettingsCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public UpdateTeacherSettingsCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(UpdateTeacherSettingsCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount teacherAccount = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)) ?? throw new DomainException("account not found");
		Teacher teacher = (await _unitOfWork.Teachers.GetByIdAsync(teacherAccount.TeacherId, cancellationToken)) ?? throw new DomainException("teacher not found");
		PhoneVisibility phoneVisibility;
		switch (request.PhoneVisibility.Trim().ToLowerInvariant())
		{
		case "public":
			phoneVisibility = PhoneVisibility.Public;
			break;
		case "afteraccept":
		case "hidden":
			phoneVisibility = PhoneVisibility.AfterAccept;
			break;
		default:
			throw new DomainException("visibility must be public or afterAccept");
		}
		PhoneVisibility phoneVisibility2 = phoneVisibility;
		teacher.SetPhone(request.Phone);
		teacher.SetPhoneVisibility(phoneVisibility2);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
