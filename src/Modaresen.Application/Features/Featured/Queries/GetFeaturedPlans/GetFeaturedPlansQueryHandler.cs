using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Application.Features.Featured.Queries.GetFeaturedPlans;

public class GetFeaturedPlansQueryHandler : IRequestHandler<GetFeaturedPlansQuery, IReadOnlyList<FeaturedPlanDto>>
{
	private readonly IUnitOfWork _unitOfWork;

	public GetFeaturedPlansQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<IReadOnlyList<FeaturedPlanDto>> Handle(GetFeaturedPlansQuery request, CancellationToken cancellationToken)
	{
		var plans = await _unitOfWork.Featured.GetPlansAsync(!request.IncludeInactive, cancellationToken);
		return plans
			.Select(p => new FeaturedPlanDto(p.Id, p.Name, p.Price, p.DurationDays, p.Grants, p.IsActive, p.SortOrder))
			.ToList();
	}
}
