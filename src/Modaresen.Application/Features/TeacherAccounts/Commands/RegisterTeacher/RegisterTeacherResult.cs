using System;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.RegisterTeacher;

public record RegisterTeacherResult(Guid TeacherId, string Slug, string Status, string Message);
