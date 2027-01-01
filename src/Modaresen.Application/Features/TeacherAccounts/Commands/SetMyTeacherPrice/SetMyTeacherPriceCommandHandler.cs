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
		bool existed = teacher.Prices.Any(p =>
			p.SubjectId == request.SubjectId && p.GradeId == request.GradeId && p.AreaId == request.AreaId && p.Mode == mode);

		teacher.SetPrice(request.SubjectId, request.GradeId, request.AreaId, mode, request.PricePerHour);
		teacher.AddArea(request.AreaId);

		// A brand new price has to be added to the context; an existing one is already tracked,
		// and marking it added would try to insert a second row with the same key.
		if (!existed)
		{
			TeacherPrice price = teacher.Prices.First(p =>
				p.SubjectId == request.SubjectId && p.GradeId == request.GradeId && p.AreaId == request.AreaId && p.Mode == mode);
			_unitOfWork.MarkAddedIfNew(price);
		}

		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
