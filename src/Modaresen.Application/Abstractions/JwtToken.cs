using System;

namespace Modaresen.Application.Abstractions;

public record JwtToken(string Value, DateTimeOffset ExpiresAt);
