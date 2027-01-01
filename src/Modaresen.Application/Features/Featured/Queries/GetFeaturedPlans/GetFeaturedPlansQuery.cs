using System.Collections.Generic;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Featured.Queries.GetFeaturedPlans;

public record GetFeaturedPlansQuery(bool IncludeInactive = false) : IRequest<IReadOnlyList<FeaturedPlanDto>>, IBaseRequest;
