using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminFeatured;

public class GetAdminFeaturedQueryHandler : IRequestHandler<GetAdminFeaturedQuery, AdminFeaturedDto>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IFeaturedQueries _queries;
	private readonly IFeatureFlags _flags;

	public GetAdminFeaturedQueryHandler(IUnitOfWork unitOfWork, IFeaturedQueries queries, IFeatureFlags flags)
	{
		_unitOfWork = unitOfWork;
		_queries = queries;
		_flags = flags;
	}

	public async Task<AdminFeaturedDto> Handle(GetAdminFeaturedQuery request, CancellationToken cancellationToken)
	{
		var plans = await _unitOfWork.Featured.GetPlansAsync(activeOnly: false, cancellationToken);
		var subscriptions = await _queries.GetAdminSubscriptionsAsync(cancellationToken);
		return new AdminFeaturedDto(
			plans.Select(p => new FeaturedPlanDto(p.Id, p.Name, p.Price, p.DurationDays, p.Grants, p.IsActive, p.SortOrder)).ToList(),
			subscriptions,
			_flags.FeaturedEnabled);
	}
}
