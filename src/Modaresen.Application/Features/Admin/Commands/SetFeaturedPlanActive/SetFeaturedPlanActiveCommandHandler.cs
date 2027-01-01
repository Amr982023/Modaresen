using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.SetFeaturedPlanActive;

public class SetFeaturedPlanActiveCommandHandler : IRequestHandler<SetFeaturedPlanActiveCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public SetFeaturedPlanActiveCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(SetFeaturedPlanActiveCommand request, CancellationToken cancellationToken)
	{
		FeaturedPlan plan = await _unitOfWork.Featured.GetPlanAsync(request.PlanId, cancellationToken)
			?? throw new DomainException("الباقة مش موجودة");
		if (request.Active)
		{
			plan.Activate();
		}
		else
		{
			plan.Deactivate();
		}
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, request.Active ? "featured.plan.activate" : "featured.plan.deactivate", "FeaturedPlan", plan.Id.ToString(), plan.Name), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
