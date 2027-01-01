using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminFees;

public class GetAdminFeesQueryHandler : IRequestHandler<GetAdminFeesQuery, IReadOnlyList<AdminFeeRowDto>>
{
	private readonly IAdminQueries _queries;

	public GetAdminFeesQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<IReadOnlyList<AdminFeeRowDto>> Handle(GetAdminFeesQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetFeesAsync(request.Period, request.Status, request.Q, cancellationToken);
	}
}
