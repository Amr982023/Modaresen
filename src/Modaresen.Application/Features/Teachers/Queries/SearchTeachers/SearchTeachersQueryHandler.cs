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
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

public class SearchTeachersQueryHandler : IRequestHandler<SearchTeachersQuery, PagedResult<TeacherCardDto>>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IFeatureFlags _flags;

	public SearchTeachersQueryHandler(IUnitOfWork unitOfWork, IFeatureFlags flags)
	{
		_unitOfWork = unitOfWork;
		_flags = flags;
	}

	public async Task<PagedResult<TeacherCardDto>> Handle(SearchTeachersQuery request, CancellationToken cancellationToken)
	{
		SearchTeachersQuery request2 = request;
		TeacherSearchCriteria criteria = new TeacherSearchCriteria(request2.SubjectId, request2.GradeId, request2.AreaId, request2.Mode, request2.MaxPrice, request2.Query, request2.Sort, request2.Page, request2.PageSize, _flags.FeaturedEnabled);
		var (source, total) = await _unitOfWork.Teachers.SearchAsync(criteria, cancellationToken);
		IReadOnlyList<Guid> featuredIds = _flags.FeaturedEnabled
			? await _unitOfWork.Featured.ActiveTeacherIdsAsync(cancellationToken)
			: Array.Empty<Guid>();
		return new PagedResult<TeacherCardDto>(source.Select(delegate(Teacher t)
		{
			TeacherPrice teacherPrice = (from p in t.Prices
				where !request2.SubjectId.HasValue || p.SubjectId == request2.SubjectId
				where !request2.GradeId.HasValue || p.GradeId == request2.GradeId
				where !request2.AreaId.HasValue || p.AreaId == request2.AreaId
				where !request2.Mode.HasValue || (SessionMode?)p.Mode == (SessionMode?)request2.Mode
				orderby p.PricePerHour
				select p).First();
			return new TeacherCardDto(t.Slug, t.Name, t.Headline, t.PhotoUrl, t.IsVerified, t.RatingAverage, t.ReviewCount, t.IsAvailableNow, teacherPrice.PricePerHour, teacherPrice.SubjectId, teacherPrice.Subject?.Name ?? string.Empty, teacherPrice.GradeId, teacherPrice.Grade?.Name ?? string.Empty, teacherPrice.AreaId, teacherPrice.Area?.Name ?? string.Empty, teacherPrice.Mode.ToString(), featuredIds.Contains(t.Id));
		}).ToList(), total, request2.Page, request2.PageSize);
	}
}
