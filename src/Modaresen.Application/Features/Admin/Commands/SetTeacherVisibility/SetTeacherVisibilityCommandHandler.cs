using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.SetTeacherVisibility;

public class SetTeacherVisibilityCommandHandler : IRequestHandler<SetTeacherVisibilityCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public SetTeacherVisibilityCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(SetTeacherVisibilityCommand request, CancellationToken cancellationToken)
	{
		Teacher teacher = (await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)) ?? throw new DomainException("teacher not found");
		if (request.Active)
		{
			teacher.Show();
		}
		else
		{
			teacher.Hide();
		}
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, request.Active ? "teacher.show" : "teacher.hide", "Teacher", teacher.Id.ToString(), teacher.Name), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
