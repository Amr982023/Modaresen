using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.Featured.Commands.RequestFeaturedSubscription;

public class RequestFeaturedSubscriptionCommandHandler : IRequestHandler<RequestFeaturedSubscriptionCommand, Guid>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IFeatureFlags _flags;

	public RequestFeaturedSubscriptionCommandHandler(IUnitOfWork unitOfWork, IFeatureFlags flags)
	{
		_unitOfWork = unitOfWork;
		_flags = flags;
	}

	public async Task<Guid> Handle(RequestFeaturedSubscriptionCommand request, CancellationToken cancellationToken)
	{
		if (!_flags.FeaturedEnabled)
		{
			throw new DomainException("الباقات المميزة مش مفعّلة حاليًا");
		}
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)
			?? throw new DomainException("account not found");
		Teacher teacher = await _unitOfWork.Teachers.GetByIdAsync(account.TeacherId, cancellationToken)
			?? throw new DomainException("teacher not found");
		FeaturedPlan plan = await _unitOfWork.Featured.GetPlanAsync(request.PlanId, cancellationToken)
			?? throw new DomainException("الباقة مش موجودة");
		if (!plan.IsActive)
		{
			throw new DomainException("الباقة مش متاحة حاليًا");
		}

		TeacherSubscription? latest = await _unitOfWork.Featured.GetLatestForTeacherAsync(teacher.Id, cancellationToken);
		if (latest != null && latest.Status == SubscriptionStatus.PendingPayment)
		{
			throw new DomainException("عندك طلب اشتراك منتظر التأكيد بالفعل");
		}

		TeacherSubscription subscription = TeacherSubscription.Request(teacher, plan, request.PaymentReference);
		await _unitOfWork.Featured.AddSubscriptionAsync(subscription, cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return subscription.Id;
	}
}
