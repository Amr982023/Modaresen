using System;

namespace Modaresen.Application.Features.StudentAccounts.Commands.RegisterStudent;

public record RegisterStudentResult(Guid StudentId, string DisplayName, string Token, DateTimeOffset ExpiresAt);
