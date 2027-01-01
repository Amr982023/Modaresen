using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.SetFeaturedPlanActive;

public record SetFeaturedPlanActiveCommand(Guid PlanId, bool Active, string AdminEmail) : IRequest<Unit>, IBaseRequest;
