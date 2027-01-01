namespace Modaresen.Application.Common.Models;

public record TeacherCardDto(
    string Slug,
    string Name,
    string Headline,
    string PhotoUrl,
    bool Verified,
    double Rating,
    int ReviewCount,
    bool AvailableNow,
    decimal PricePerHour,
    int SubjectId,
    string SubjectName,
    int GradeId,
    string GradeName,
    int AreaId,
    string AreaName,
    string Mode);
