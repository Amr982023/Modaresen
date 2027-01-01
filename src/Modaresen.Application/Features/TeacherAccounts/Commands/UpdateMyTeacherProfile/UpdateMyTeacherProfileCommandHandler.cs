using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.UpdateMyTeacherProfile;

public class UpdateMyTeacherProfileCommandHandler : IRequestHandler<UpdateMyTeacherProfileCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public UpdateMyTeacherProfileCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(UpdateMyTeacherProfileCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)
			?? throw new DomainException("account not found");
		Teacher teacher = await _unitOfWork.Teachers.GetForOwnerAsync(account.TeacherId, cancellationToken)
			?? throw new DomainException("teacher not found");

		teacher.UpdateOwnProfile(request.Headline, request.Bio, request.YearsExperience, request.AvailableNow, request.HomeAreaId);
		if (request.PhotoUrl != null)
		{
			teacher.SetPhoto(request.PhotoUrl);
		}
		teacher.AddArea(request.HomeAreaId);

		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
