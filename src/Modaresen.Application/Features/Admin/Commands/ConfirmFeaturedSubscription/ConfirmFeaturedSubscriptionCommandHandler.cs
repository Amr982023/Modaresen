using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.Admin.Commands.ConfirmFeaturedSubscription;

public class ConfirmFeaturedSubscriptionCommandHandler : IRequestHandler<ConfirmFeaturedSubscriptionCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public ConfirmFeaturedSubscriptionCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(ConfirmFeaturedSubscriptionCommand request, CancellationToken cancellationToken)
	{
		TeacherSubscription subscription = await _unitOfWork.Featured.GetByIdAsync(request.SubscriptionId, cancellationToken)
			?? throw new DomainException("الاشتراك مش موجود");
		if (subscription.Status != SubscriptionStatus.PendingPayment)
		{
			throw new DomainException("الاشتراك ده مش منتظر تأكيد");
		}

		if (request.Activate)
		{
			subscription.Activate(request.AdminEmail);
		}
		else
		{
			subscription.Reject(request.Note, request.AdminEmail);
		}

		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(
			request.AdminEmail,
			request.Activate ? "featured.subscription.activate" : "featured.subscription.reject",
			"TeacherSubscription",
			subscription.Id.ToString(),
			subscription.PlanName), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
