using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.RemoveMyTeacherPrice;

public class RemoveMyTeacherPriceCommandHandler : IRequestHandler<RemoveMyTeacherPriceCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public RemoveMyTeacherPriceCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(RemoveMyTeacherPriceCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)
			?? throw new DomainException("account not found");
		Teacher teacher = await _unitOfWork.Teachers.GetForOwnerAsync(account.TeacherId, cancellationToken)
			?? throw new DomainException("teacher not found");

		teacher.RemovePrice(request.SubjectId, request.GradeId, request.AreaId, (SessionMode)request.Mode);

		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
