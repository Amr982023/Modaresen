using System;
using System.Collections.Generic;

namespace Modaresen.Domain.Abstractions;

public record StudentHistoryRow(Guid StudentId, string DisplayName, string Email, IReadOnlyList<StudentRequestRow> Requests, IReadOnlyList<StudentReviewRow> Reviews);
