using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.RestoreTeacher;

public class RestoreTeacherCommandHandler : IRequestHandler<RestoreTeacherCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public RestoreTeacherCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(RestoreTeacherCommand request, CancellationToken cancellationToken)
	{
		Teacher teacher = (await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)) ?? throw new DomainException("teacher not found");
		teacher.Restore();
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "teacher.restore", "Teacher", teacher.Id.ToString(), teacher.Name), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
