using System;

namespace Modaresen.Domain.Abstractions;

public record ContactRequestStatusRow(Guid Id, string Status, string TeacherName, string TeacherSlug, string? TeacherPhone, bool PhoneVisible, DateTimeOffset CreatedAt, DateTimeOffset? AcceptedAt);
