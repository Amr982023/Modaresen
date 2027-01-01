using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.ConfirmFeaturedSubscription;

/// <summary>An admin confirming the Vodafone Cash transfer, or turning the request down.</summary>
public record ConfirmFeaturedSubscriptionCommand(Guid SubscriptionId, bool Activate, string Note, string AdminEmail) : IRequest<Unit>, IBaseRequest;
