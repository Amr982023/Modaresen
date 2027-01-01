using System;

namespace Modaresen.Application.Common.Models;

public record AdminFeeRowDto(Guid Id, Guid TeacherId, string TeacherName, string TeacherSlug, string Period, decimal Amount, string Status, DateTimeOffset? DueAt, DateTimeOffset? PaidAt, string Note);
