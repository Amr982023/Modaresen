using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.AddTeacherVideo;

public class AddTeacherVideoCommandHandler : IRequestHandler<AddTeacherVideoCommand, string>
{
	private readonly IUnitOfWork _unitOfWork;

	public AddTeacherVideoCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<string> Handle(AddTeacherVideoCommand request, CancellationToken cancellationToken)
	{
		if (!YouTubeLink.TryParse(request.Url, out string videoId))
		{
			throw new DomainException("الرابط لازم يكون رابط فيديو يوتيوب");
		}
		TeacherAccount teacherAccount = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)) ?? throw new DomainException("account not found");
		Teacher obj = (await _unitOfWork.Teachers.GetWithVideosAsync(teacherAccount.TeacherId, cancellationToken)) ?? throw new DomainException("teacher not found");
		obj.AddVideo(videoId, request.Title ?? string.Empty);
		foreach (TeacherVideo item in obj.Videos.Where((TeacherVideo v) => v.VideoId == videoId))
		{
			_unitOfWork.MarkAddedIfNew(item);
		}
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return videoId;
	}
}
