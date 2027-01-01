using System;

namespace Modaresen.Domain.Abstractions;

public record StudentReviewRow(Guid Id, string TeacherName, string TeacherSlug, int Score, string Text, DateTimeOffset CreatedAt);
