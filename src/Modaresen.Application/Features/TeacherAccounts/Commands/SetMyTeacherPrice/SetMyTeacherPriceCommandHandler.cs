using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.SetMyTeacherPrice;

public class SetMyTeacherPriceCommandHandler : IRequestHandler<SetMyTeacherPriceCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public SetMyTeacherPriceCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(SetMyTeacherPriceCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)
			?? throw new DomainException("account not found");
		Teacher teacher = await _unitOfWork.Teachers.GetForOwnerAsync(account.TeacherId, cancellationToken)
			?? throw new DomainException("teacher not found");

		SessionMode mode = (SessionMode)request.Mode;
		teacher.SetPrice(request.SubjectId, request.GradeId, request.AreaId, mode, request.PricePerHour);
		teacher.AddArea(request.AreaId);

		TeacherPrice price = teacher.Prices.First(p =>
			p.SubjectId == request.SubjectId && p.GradeId == request.GradeId && p.AreaId == request.AreaId && p.Mode == mode);
		_unitOfWork.MarkAddedIfNew(price);

		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
