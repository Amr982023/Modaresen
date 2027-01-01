using MediatR;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

public class SearchTeachersQueryHandler : IRequestHandler<SearchTeachersQuery, PagedResult<TeacherCardDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchTeachersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<PagedResult<TeacherCardDto>> Handle(SearchTeachersQuery request, CancellationToken cancellationToken)
    {
        var criteria = new TeacherSearchCriteria(
            request.SubjectId,
            request.GradeId,
            request.AreaId,
            request.Mode,
            request.MaxPrice,
            request.Query,
            request.Sort,
            request.Page,
            request.PageSize);

        var (teachers, total) = await _unitOfWork.Teachers.SearchAsync(criteria, cancellationToken);

        var items = teachers.Select(t =>
        {
            // The card shows the cheapest price point that matches the visitor's filter.
            var price = t.Prices
                .Where(p => request.SubjectId is null || p.SubjectId == request.SubjectId)
                .Where(p => request.GradeId is null || p.GradeId == request.GradeId)
                .Where(p => request.AreaId is null || p.AreaId == request.AreaId)
                .Where(p => request.Mode is null || (int)p.Mode == request.Mode)
                .OrderBy(p => p.PricePerHour)
                .First();

            return new TeacherCardDto(
                t.Slug,
                t.Name,
                t.Headline,
                t.PhotoUrl,
                t.IsVerified,
                t.RatingAverage,
                t.ReviewCount,
                t.IsAvailableNow,
                price.PricePerHour,
                price.SubjectId,
                price.Subject?.Name ?? string.Empty,
                price.GradeId,
                price.Grade?.Name ?? string.Empty,
                price.AreaId,
                price.Area?.Name ?? string.Empty,
                price.Mode.ToString());
        }).ToList();

        return new PagedResult<TeacherCardDto>(items, total, request.Page, request.PageSize);
    }
}
