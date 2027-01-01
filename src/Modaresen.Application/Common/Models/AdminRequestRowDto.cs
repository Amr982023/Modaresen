using System;

namespace Modaresen.Application.Common.Models;

public record AdminRequestRowDto(Guid Id, string TeacherName, string StudentName, string Subject, string Grade, string Area, string Mode, string Status, DateTimeOffset CreatedAt, DateTimeOffset? AcceptedAt, DateTimeOffset? ConfirmedAt);
