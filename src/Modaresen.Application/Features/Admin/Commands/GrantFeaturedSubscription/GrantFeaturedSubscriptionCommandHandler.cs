using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.GrantFeaturedSubscription;

public class GrantFeaturedSubscriptionCommandHandler : IRequestHandler<GrantFeaturedSubscriptionCommand, Guid>
{
	private readonly IUnitOfWork _unitOfWork;

	public GrantFeaturedSubscriptionCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Guid> Handle(GrantFeaturedSubscriptionCommand request, CancellationToken cancellationToken)
	{
		Teacher teacher = await _unitOfWork.Teachers.GetByIdAsync(request.TeacherId, cancellationToken)
			?? throw new DomainException("المدرس مش موجود");
		FeaturedPlan plan = await _unitOfWork.Featured.GetPlanAsync(request.PlanId, cancellationToken)
			?? throw new DomainException("الباقة مش موجودة");

		TeacherSubscription subscription = TeacherSubscription.Grant(teacher, plan, request.Note, request.AdminEmail);
		await _unitOfWork.Featured.AddSubscriptionAsync(subscription, cancellationToken);
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "featured.subscription.grant", "TeacherSubscription", subscription.Id.ToString(), $"{teacher.Name} — {plan.Name}"), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return subscription.Id;
	}
}
