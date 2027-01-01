using System.Collections.Generic;

namespace Modaresen.Application.Common.Models;

public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize)
{
	public bool HasMore => Page * PageSize < Total;
}
