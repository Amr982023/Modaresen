using System;

namespace Modaresen.Application.Common.Models;

public record AdminReviewRowDto(Guid Id, string TeacherName, string TeacherSlug, int Score, string Text, string StudentName, DateTimeOffset CreatedAt);
