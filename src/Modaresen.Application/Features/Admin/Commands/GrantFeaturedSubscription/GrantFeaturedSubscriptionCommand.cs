using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.GrantFeaturedSubscription;

/// <summary>For money taken in person: the admin records the subscription and it is active at once.</summary>
public record GrantFeaturedSubscriptionCommand(Guid TeacherId, Guid PlanId, string Note, string AdminEmail) : IRequest<Guid>, IBaseRequest;
