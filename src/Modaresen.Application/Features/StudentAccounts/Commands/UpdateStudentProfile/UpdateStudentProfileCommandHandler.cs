using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.StudentAccounts.Commands.UpdateStudentProfile;

public class UpdateStudentProfileCommandHandler : IRequestHandler<UpdateStudentProfileCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	public UpdateStudentProfileCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<bool> Handle(UpdateStudentProfileCommand request, CancellationToken cancellationToken)
	{
		StudentAccount account = (await _unitOfWork.StudentAccounts.GetByIdAsync(request.StudentAccountId, cancellationToken)) ?? throw new DomainException("الحساب مش موجود");
		account.Rename(request.DisplayName);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return true;
	}
}
