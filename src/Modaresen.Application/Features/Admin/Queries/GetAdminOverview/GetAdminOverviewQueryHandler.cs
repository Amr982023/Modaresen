using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminOverview;

public class GetAdminOverviewQueryHandler : IRequestHandler<GetAdminOverviewQuery, AdminOverviewDto>
{
	private readonly IAdminQueries _queries;

	public GetAdminOverviewQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<AdminOverviewDto> Handle(GetAdminOverviewQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetOverviewAsync(cancellationToken);
	}
}
