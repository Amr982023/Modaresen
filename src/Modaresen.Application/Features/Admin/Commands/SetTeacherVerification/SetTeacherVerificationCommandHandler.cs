using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.Admin.Commands.SetTeacherVerification;

public class SetTeacherVerificationCommandHandler : IRequestHandler<SetTeacherVerificationCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public SetTeacherVerificationCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(SetTeacherVerificationCommand request, CancellationToken cancellationToken)
	{
		Teacher teacher = (await _unitOfWork.Teachers.GetWithVerificationsAsync(request.Id, cancellationToken)) ?? throw new DomainException("teacher not found");
		HashSet<VerificationKind> existingKinds = teacher.Verifications.Select((VerificationRecord v) => v.Kind).ToHashSet();
		if (request.Verified)
		{
			teacher.VerifyAll(request.Detail ?? "تم التحقق من الأوراق في المركز");
		}
		else
		{
			VerificationKind[] values = Enum.GetValues<VerificationKind>();
			foreach (VerificationKind kind in values)
			{
				teacher.SetVerification(kind, verified: false);
			}
		}
		foreach (VerificationRecord item in teacher.Verifications.Where((VerificationRecord v) => !existingKinds.Contains(v.Kind)))
		{
			_unitOfWork.MarkAdded(item);
		}
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, request.Verified ? "teacher.verify" : "teacher.unverify", "Teacher", teacher.Id.ToString(), teacher.Name), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
