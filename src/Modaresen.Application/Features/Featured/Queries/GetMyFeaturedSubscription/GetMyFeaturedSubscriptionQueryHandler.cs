using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Featured.Queries.GetMyFeaturedSubscription;

public class GetMyFeaturedSubscriptionQueryHandler : IRequestHandler<GetMyFeaturedSubscriptionQuery, MySubscriptionDto?>
{
	private readonly IUnitOfWork _unitOfWork;

	public GetMyFeaturedSubscriptionQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<MySubscriptionDto?> Handle(GetMyFeaturedSubscriptionQuery request, CancellationToken cancellationToken)
	{
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)
			?? throw new AuthenticationFailedException("account not found");
		TeacherSubscription? subscription = await _unitOfWork.Featured.GetLatestForTeacherAsync(account.TeacherId, cancellationToken);
		if (subscription == null)
		{
			return null;
		}
		DateTimeOffset now = DateTimeOffset.UtcNow;
		return new MySubscriptionDto(
			subscription.Id,
			subscription.PlanName,
			subscription.PricePaid,
			subscription.Status.ToString(),
			subscription.PaymentReference,
			subscription.Note,
			subscription.CreatedAt,
			subscription.ActivatedAt,
			subscription.ExpiresAt,
			subscription.IsActive(now));
	}
}
