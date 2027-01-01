using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

public record SearchTeachersQuery(
    int? SubjectId,
    int? GradeId,
    int? AreaId,
    int? Mode,
    decimal? MaxPrice,
    string? Query,
    string Sort = "rating",
    int Page = 1,
    int PageSize = 6) : IRequest<PagedResult<TeacherCardDto>>;
