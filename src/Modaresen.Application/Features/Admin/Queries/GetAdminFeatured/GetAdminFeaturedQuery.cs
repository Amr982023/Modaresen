using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminFeatured;

public record AdminFeaturedDto(
	IReadOnlyList<FeaturedPlanDto> Plans,
	IReadOnlyList<AdminSubscriptionRowDto> Subscriptions,
	bool Enabled);

public record GetAdminFeaturedQuery() : IRequest<AdminFeaturedDto>, IBaseRequest;
