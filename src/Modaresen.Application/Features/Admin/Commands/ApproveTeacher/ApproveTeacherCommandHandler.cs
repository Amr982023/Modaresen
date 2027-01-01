using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.ApproveTeacher;

public class ApproveTeacherCommandHandler : IRequestHandler<ApproveTeacherCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public ApproveTeacherCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(ApproveTeacherCommand request, CancellationToken cancellationToken)
	{
		Teacher teacher = (await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)) ?? throw new DomainException("teacher not found");
		teacher.Approve(request.AdminEmail);
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "teacher.approve", "Teacher", teacher.Id.ToString(), teacher.Name), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
