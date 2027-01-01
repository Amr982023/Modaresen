using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminReviews;

public class GetAdminReviewsQueryHandler : IRequestHandler<GetAdminReviewsQuery, PagedResult<AdminReviewRowDto>>
{
	private readonly IAdminQueries _queries;

	public GetAdminReviewsQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<PagedResult<AdminReviewRowDto>> Handle(GetAdminReviewsQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetReviewsAsync(request.Q, request.Page, request.PageSize, cancellationToken);
	}
}
