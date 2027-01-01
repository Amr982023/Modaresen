using System;

namespace Modaresen.Application.Common.Models;

public record AdminActivityDto(string Kind, string Title, string Detail, DateTimeOffset At);
