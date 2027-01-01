using System;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.TeacherLogin;

public record TeacherLoginResult(string Token, DateTimeOffset ExpiresAt, Guid TeacherId, string Status, string RejectionReason);
