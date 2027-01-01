using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.RemoveTeacherVideo;

public class RemoveTeacherVideoCommandHandler : IRequestHandler<RemoveTeacherVideoCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public RemoveTeacherVideoCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(RemoveTeacherVideoCommand request, CancellationToken cancellationToken)
	{
		Guid teacherId = (await _unitOfWork.TeacherVideos.GetTeacherIdAsync(request.VideoId, cancellationToken)) ?? throw new DomainException("video not found");
		Guid? accountId = request.AccountId;
		if (accountId.HasValue)
		{
			Guid valueOrDefault = accountId.GetValueOrDefault();
			TeacherAccount teacherAccount = await _unitOfWork.TeacherAccounts.GetByIdAsync(valueOrDefault, cancellationToken);
			if (teacherAccount == null || teacherAccount.TeacherId != teacherId)
			{
				throw new DomainException("this video is not yours");
			}
		}
		Teacher teacher = (await _unitOfWork.Teachers.GetWithVideosAsync(teacherId, cancellationToken)) ?? throw new DomainException("teacher not found");
		teacher.RemoveVideo(request.VideoId);
		if (!string.IsNullOrWhiteSpace(request.AdminEmail))
		{
			await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "video.remove", "TeacherVideo", request.VideoId.ToString(), teacher.Name), cancellationToken);
		}
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
