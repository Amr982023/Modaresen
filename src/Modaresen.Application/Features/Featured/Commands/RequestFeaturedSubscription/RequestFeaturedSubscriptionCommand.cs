using System;
using MediatR;

namespace Modaresen.Application.Features.Featured.Commands.RequestFeaturedSubscription;

public record RequestFeaturedSubscriptionCommand(Guid AccountId, Guid PlanId, string PaymentReference) : IRequest<Guid>, IBaseRequest;
