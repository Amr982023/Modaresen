using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.ApplyFee;

public class ApplyFeeCommandHandler : IRequestHandler<ApplyFeeCommand, ApplyFeeResult>
{
	private readonly IUnitOfWork _unitOfWork;

	public ApplyFeeCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<ApplyFeeResult> Handle(ApplyFeeCommand request, CancellationToken cancellationToken)
	{
		string period = request.Period.Trim();
		IReadOnlyList<Teacher> readOnlyList = await _unitOfWork.Teachers.GetBillableAsync(cancellationToken);
		int created = 0;
		int skipped = 0;
		foreach (Teacher teacher in readOnlyList)
		{
			if (await _unitOfWork.Fees.GetForTeacherAsync(teacher.Id, period, cancellationToken) != null)
			{
				skipped++;
				continue;
			}
			await _unitOfWork.Fees.AddAsync(FeeCharge.Create(teacher.Id, period, request.Amount, request.DueAt), cancellationToken);
			created++;
		}
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "fees.apply", "FeeCharge", period, $"amount={request.Amount}; created={created}; skipped={skipped}"), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return new ApplyFeeResult(created, skipped, period);
	}
}
