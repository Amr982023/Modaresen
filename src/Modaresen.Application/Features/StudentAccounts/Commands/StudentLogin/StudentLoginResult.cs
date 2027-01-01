using System;

namespace Modaresen.Application.Features.StudentAccounts.Commands.StudentLogin;

public record StudentLoginResult(string Token, DateTimeOffset ExpiresAt, Guid StudentId, string DisplayName);
