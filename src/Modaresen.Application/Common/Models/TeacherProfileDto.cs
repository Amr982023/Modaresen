namespace Modaresen.Application.Common.Models;

public record PriceDto(int SubjectId, string SubjectName, int GradeId, string GradeName, int AreaId, string AreaName, string Mode, decimal PricePerHour);

public record VerificationDto(string Kind, string Label, string Detail, bool Verified);

public record ReviewDto(string Author, string GradeName, string Mode, int Score, string Text, DateTimeOffset ConfirmedAt);

public record TeacherProfileDto(
    string Slug,
    string Name,
    string Headline,
    string PhotoUrl,
    string CoverUrl,
    bool Verified,
    double Rating,
    int ReviewCount,
    int ConfirmedSessions,
    bool AvailableNow,
    string HomeAreaName,
    IReadOnlyList<string> Areas,
    IReadOnlyList<string> Modes,
    IReadOnlyList<string> Bio,
    IReadOnlyList<PriceDto> Prices,
    IReadOnlyList<VerificationDto> Verification,
    IReadOnlyList<ReviewDto> Reviews);
