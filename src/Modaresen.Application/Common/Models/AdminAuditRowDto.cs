using System;

namespace Modaresen.Application.Common.Models;

public record AdminAuditRowDto(Guid Id, string AdminEmail, string Action, string EntityType, string EntityId, string Detail, DateTimeOffset At);
