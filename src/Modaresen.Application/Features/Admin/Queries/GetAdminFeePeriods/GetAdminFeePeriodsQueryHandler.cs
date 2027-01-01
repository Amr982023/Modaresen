using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminFeePeriods;

public class GetAdminFeePeriodsQueryHandler : IRequestHandler<GetAdminFeePeriodsQuery, IReadOnlyList<AdminFeePeriodDto>>
{
	private readonly IAdminQueries _queries;

	public GetAdminFeePeriodsQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<IReadOnlyList<AdminFeePeriodDto>> Handle(GetAdminFeePeriodsQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetFeePeriodsAsync(cancellationToken);
	}
}
