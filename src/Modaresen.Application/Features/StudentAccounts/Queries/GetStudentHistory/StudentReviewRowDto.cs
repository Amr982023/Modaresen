using System;

namespace Modaresen.Application.Features.StudentAccounts.Queries.GetStudentHistory;

public record StudentReviewRowDto(Guid Id, string TeacherName, string TeacherSlug, int Score, string Text, DateTimeOffset CreatedAt);
