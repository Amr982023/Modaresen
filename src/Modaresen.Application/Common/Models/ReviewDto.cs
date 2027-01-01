using System;

namespace Modaresen.Application.Common.Models;

public record ReviewDto(string Author, string GradeName, string Mode, int Score, string Text, DateTimeOffset ConfirmedAt);
