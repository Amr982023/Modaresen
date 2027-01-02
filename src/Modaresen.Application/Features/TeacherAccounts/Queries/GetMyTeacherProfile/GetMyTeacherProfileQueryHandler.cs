using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.TeacherAccounts.Queries.GetMyTeacherProfile;

public class GetMyTeacherProfileQueryHandler : IRequestHandler<GetMyTeacherProfileQuery, MyTeacherProfileDto>
{
	private readonly IUnitOfWork _unitOfWork;

	public GetMyTeacherProfileQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<MyTeacherProfileDto> Handle(GetMyTeacherProfileQuery request, CancellationToken cancellationToken)
	{
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)
			?? throw new AuthenticationFailedException("account not found");
		Teacher teacher = await _unitOfWork.Teachers.GetForOwnerAsync(account.TeacherId, cancellationToken)
			?? throw new DomainException("teacher not found");

		List<MyTeacherPriceDto> prices = teacher.Prices
			.Select(p => new MyTeacherPriceDto(
				p.SubjectId, p.Subject?.Name ?? string.Empty,
				p.GradeId, p.Grade?.Name ?? string.Empty,
				p.AreaId, p.Area?.Name ?? string.Empty,
				(int)p.Mode, ModeName(p.Mode),
				p.PricePerHour))
			.ToList();

		List<MyTeacherVideoDto> videos = teacher.Videos
			.Select(v => new MyTeacherVideoDto(v.Id, v.VideoId, v.Title))
			.ToList();

		return new MyTeacherProfileDto(
			teacher.Id,
			teacher.Slug,
			teacher.Name,
			teacher.Headline,
			teacher.Bio,
			teacher.YearsExperience,
			teacher.IsAvailableNow,
			teacher.PhotoUrl,
			teacher.HomeAreaId,
			teacher.HomeArea?.Name ?? string.Empty,
			teacher.PhoneNumber,
			teacher.PhoneVisibility.ToString(),
			teacher.PublicationStatus.ToString(),
			teacher.RejectionReason,
			teacher.IsVerified,
			teacher.IsActive,
			teacher.RatingAverage,
			teacher.ReviewCount,
			teacher.ConfirmedSessions,
			prices,
			videos,
			account.EmailVerified,
			account.Email);
	}

	private static string ModeName(SessionMode mode) => mode == SessionMode.Online ? "أونلاين" : "حضوري";
}
