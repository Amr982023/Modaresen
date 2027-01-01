namespace Modaresen.Application.Common.Models;

/// <summary>Everything the dashboard shows on its home screen, counted in one round trip.</summary>
public record AdminOverviewDto(
    int TeachersTotal,
    int TeachersActive,
    int TeachersHidden,
    int TeachersVerified,
    int TeachersDeleted,
    int ReviewsTotal,
    double RatingAverage,
    int RequestsTotal,
    int RequestsPending,
    int RequestsAccepted,
    int RequestsConfirmed,
    int RequestsClosed,
    int FeesCharged,
    int FeesPaid,
    int FeesUnpaid,
    int FeesWaived,
    decimal FeesCollected,
    decimal FeesOutstanding,
    string CurrentPeriod,
    decimal CurrentPeriodAmount,
    int BlockedIps,
    IReadOnlyList<AdminActivityDto> RecentActivity);

public record AdminActivityDto(string Kind, string Title, string Detail, DateTimeOffset At);

public record AdminTeacherRowDto(
    Guid Id,
    string Slug,
    string Name,
    string Headline,
    string PhotoUrl,
    bool IsActive,
    bool IsDeleted,
    bool IsVerified,
    double Rating,
    int ReviewCount,
    int ConfirmedSessions,
    string HomeArea,
    int YearsExperience,
    bool AvailableNow,
    decimal? MinPrice,
    int PriceCount,
    DateTimeOffset CreatedAt,
    string FeeStatus,
    decimal? FeeAmount,
    string? FeePeriod);

public record AdminTeacherFilter(
    string? Q,
    string? Status,
    bool? Verified,
    string? FeeStatus,
    string? Period,
    string Sort,
    int Page,
    int PageSize);

public record AdminVerificationDto(string Kind, string Detail, bool IsVerified);

public record AdminPriceDto(
    int SubjectId,
    string Subject,
    int GradeId,
    string Grade,
    int AreaId,
    string Area,
    string Mode,
    decimal PricePerHour);

public record AdminTeacherDetailDto(
    Guid Id,
    string Slug,
    string Name,
    string Headline,
    string Bio,
    int YearsExperience,
    bool AvailableNow,
    int HomeAreaId,
    bool IsActive,
    bool IsDeleted,
    bool IsVerified,
    string PhotoUrl,
    IReadOnlyList<AdminVerificationDto> Verifications,
    IReadOnlyList<AdminPriceDto> Prices);

public record AdminReviewRowDto(
    Guid Id,
    string TeacherName,
    string TeacherSlug,
    int Score,
    string Text,
    string StudentName,
    DateTimeOffset CreatedAt);

public record AdminRequestRowDto(
    Guid Id,
    string TeacherName,
    string StudentName,
    string Subject,
    string Grade,
    string Area,
    string Mode,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? AcceptedAt,
    DateTimeOffset? ConfirmedAt);

public record AdminFeeRowDto(
    Guid Id,
    Guid TeacherId,
    string TeacherName,
    string TeacherSlug,
    string Period,
    decimal Amount,
    string Status,
    DateTimeOffset? DueAt,
    DateTimeOffset? PaidAt,
    string Note);

public record AdminFeePeriodDto(
    string Period,
    int Charged,
    int Paid,
    int Unpaid,
    decimal Collected,
    decimal Outstanding);

public record AdminBlockedIpDto(Guid Id, string IpAddress, string Reason, string CreatedBy, DateTimeOffset CreatedAt);

public record AdminAuditRowDto(
    Guid Id,
    string AdminEmail,
    string Action,
    string EntityType,
    string EntityId,
    string Detail,
    DateTimeOffset At);

public record AdminLookupDto(int Id, string Name);

public record AdminLookupsDto(
    IReadOnlyList<AdminLookupDto> Subjects,
    IReadOnlyList<AdminLookupDto> Grades,
    IReadOnlyList<AdminLookupDto> Areas,
    IReadOnlyList<string> Periods);
