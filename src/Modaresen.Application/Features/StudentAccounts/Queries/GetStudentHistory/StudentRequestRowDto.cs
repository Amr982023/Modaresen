using System;

namespace Modaresen.Application.Features.StudentAccounts.Queries.GetStudentHistory;

public record StudentRequestRowDto(Guid Id, string TeacherName, string TeacherSlug, string Status, DateTimeOffset CreatedAt, DateTimeOffset? AcceptedAt, bool CanReview, bool HasReview, bool StudentConfirmed, bool TeacherConfirmed);
