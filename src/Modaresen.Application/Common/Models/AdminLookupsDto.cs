using System.Collections.Generic;

namespace Modaresen.Application.Common.Models;

public record AdminLookupsDto(IReadOnlyList<AdminLookupDto> Subjects, IReadOnlyList<AdminLookupDto> Grades, IReadOnlyList<AdminLookupDto> Areas, IReadOnlyList<string> Periods);
