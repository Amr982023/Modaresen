using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.RejectTeacher;

public class RejectTeacherCommandHandler : IRequestHandler<RejectTeacherCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public RejectTeacherCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(RejectTeacherCommand request, CancellationToken cancellationToken)
	{
		Teacher teacher = (await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)) ?? throw new DomainException("teacher not found");
		teacher.Reject(request.Reason, request.AdminEmail);
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "teacher.reject", "Teacher", teacher.Id.ToString(), teacher.Name + ": " + request.Reason), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
