using System;

namespace Modaresen.Domain.Abstractions;

public record StudentRequestRow(Guid Id, string TeacherName, string TeacherSlug, string Status, DateTimeOffset CreatedAt, DateTimeOffset? AcceptedAt, bool CanReview, bool HasReview, bool StudentConfirmed, bool TeacherConfirmed);
