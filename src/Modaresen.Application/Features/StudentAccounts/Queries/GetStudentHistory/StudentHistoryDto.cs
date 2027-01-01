using System;
using System.Collections.Generic;

namespace Modaresen.Application.Features.StudentAccounts.Queries.GetStudentHistory;

public record StudentHistoryDto(Guid StudentId, string DisplayName, string Email, IReadOnlyList<StudentRequestRowDto> Requests, IReadOnlyList<StudentReviewRowDto> Reviews);
