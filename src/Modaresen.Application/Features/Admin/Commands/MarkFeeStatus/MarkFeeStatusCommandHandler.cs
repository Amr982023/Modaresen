using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.MarkFeeStatus;

public class MarkFeeStatusCommandHandler : IRequestHandler<MarkFeeStatusCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public MarkFeeStatusCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(MarkFeeStatusCommand request, CancellationToken cancellationToken)
	{
		FeeCharge feeCharge = (await _unitOfWork.Fees.GetByIdAsync(request.FeeId, cancellationToken)) ?? throw new DomainException("fee not found");
		switch (request.Status.Trim().ToLowerInvariant())
		{
		case "paid":
			feeCharge.MarkPaid();
			break;
		case "unpaid":
			feeCharge.MarkUnpaid();
			break;
		case "waived":
			feeCharge.Waive();
			break;
		default:
			throw new DomainException("status must be paid, unpaid or waived");
		}
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "fee." + request.Status.ToLowerInvariant(), "FeeCharge", feeCharge.Id.ToString(), $"{feeCharge.PeriodLabel} {feeCharge.Amount}"), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
