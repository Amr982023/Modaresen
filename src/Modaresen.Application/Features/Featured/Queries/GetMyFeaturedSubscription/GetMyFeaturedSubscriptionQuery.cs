using System;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Featured.Queries.GetMyFeaturedSubscription;

public record GetMyFeaturedSubscriptionQuery(Guid AccountId) : IRequest<MySubscriptionDto?>, IBaseRequest;
