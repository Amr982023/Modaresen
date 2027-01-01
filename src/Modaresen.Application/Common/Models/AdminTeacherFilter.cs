namespace Modaresen.Application.Common.Models;

public record AdminTeacherFilter(string? Q, string? Status, bool? Verified, string? FeeStatus, string? Period, string Sort, int Page, int PageSize);
