using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminRequests;

public class GetAdminRequestsQueryHandler : IRequestHandler<GetAdminRequestsQuery, PagedResult<AdminRequestRowDto>>
{
	private readonly IAdminQueries _queries;

	public GetAdminRequestsQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<PagedResult<AdminRequestRowDto>> Handle(GetAdminRequestsQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetRequestsAsync(request.Status, request.Q, request.Page, request.PageSize, cancellationToken);
	}
}
