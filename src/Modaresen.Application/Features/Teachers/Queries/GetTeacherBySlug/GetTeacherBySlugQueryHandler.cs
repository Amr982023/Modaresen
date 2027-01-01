using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;

public class GetTeacherBySlugQueryHandler : IRequestHandler<GetTeacherBySlugQuery, TeacherProfileDto?>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IFeatureFlags _flags;

	public GetTeacherBySlugQueryHandler(IUnitOfWork unitOfWork, IFeatureFlags flags)
	{
		_unitOfWork = unitOfWork;
		_flags = flags;
	}

	public async Task<TeacherProfileDto?> Handle(GetTeacherBySlugQuery request, CancellationToken cancellationToken)
	{
		Teacher teacher = await _unitOfWork.Teachers.GetBySlugAsync(request.Slug, cancellationToken);
		if (teacher == null)
		{
			return null;
		}
		IReadOnlyList<Review> source = await _unitOfWork.Reviews.GetForTeacherAsync(teacher.Id, cancellationToken);
		bool featured = _flags.FeaturedEnabled && await _unitOfWork.Featured.IsActiveAsync(teacher.Id, cancellationToken);
		return new TeacherProfileDto(teacher.Slug, teacher.Name, teacher.Headline, teacher.PhotoUrl, teacher.CoverUrl, teacher.IsVerified, teacher.RatingAverage, teacher.ReviewCount, teacher.ConfirmedSessions, teacher.IsAvailableNow, teacher.HomeArea?.Name ?? string.Empty, teacher.Areas.Select((TeacherArea a) => a.Area?.Name ?? string.Empty).ToList(), teacher.Prices.Select((TeacherPrice p) => p.Mode.ToString()).Distinct().ToList(), teacher.Bio.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList(), teacher.Prices.Select((TeacherPrice p) => new PriceDto(p.SubjectId, p.Subject?.Name ?? string.Empty, p.GradeId, p.Grade?.Name ?? string.Empty, p.AreaId, p.Area?.Name ?? string.Empty, p.Mode.ToString(), p.PricePerHour)).ToList(), teacher.Verifications.Select((VerificationRecord v) => new VerificationDto(v.Kind.ToString(), v.Kind.ToString(), v.Detail, v.IsVerified)).ToList(), source.Select((Review r) => new ReviewDto("طالب", string.Empty, string.Empty, r.Score, r.Text, r.CreatedAt)).ToList(), teacher.ShowsPhonePublicly ? teacher.PhoneNumber : null, teacher.ShowsPhonePublicly, (from v in teacher.Videos
			orderby v.Position
			select new VideoDto(v.VideoId, v.Title)).ToList(), featured);
	}
}
