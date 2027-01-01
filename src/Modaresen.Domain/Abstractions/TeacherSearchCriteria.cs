namespace Modaresen.Domain.Abstractions;

public record TeacherSearchCriteria(int? SubjectId, int? GradeId, int? AreaId, int? Mode, decimal? MaxPrice, string? Query, string Sort, int Page, int PageSize, bool FeaturedFirst = false);
