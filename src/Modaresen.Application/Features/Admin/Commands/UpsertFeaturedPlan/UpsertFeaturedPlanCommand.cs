using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.UpsertFeaturedPlan;

public record UpsertFeaturedPlanCommand(
	Guid? Id,
	string Name,
	decimal Price,
	int DurationDays,
	string Grants,
	int SortOrder,
	string AdminEmail) : IRequest<Guid>, IBaseRequest;
