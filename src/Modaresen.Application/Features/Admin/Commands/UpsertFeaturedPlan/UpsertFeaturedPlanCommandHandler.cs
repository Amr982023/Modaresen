using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.UpsertFeaturedPlan;

public class UpsertFeaturedPlanCommandHandler : IRequestHandler<UpsertFeaturedPlanCommand, Guid>
{
	private readonly IUnitOfWork _unitOfWork;

	public UpsertFeaturedPlanCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Guid> Handle(UpsertFeaturedPlanCommand request, CancellationToken cancellationToken)
	{
		FeaturedPlan plan;
		string action;
		if (request.Id.HasValue)
		{
			plan = await _unitOfWork.Featured.GetPlanAsync(request.Id.Value, cancellationToken)
				?? throw new DomainException("الباقة مش موجودة");
			plan.Update(request.Name, request.Price, request.DurationDays, request.Grants, request.SortOrder);
			action = "featured.plan.update";
		}
		else
		{
			plan = FeaturedPlan.Create(request.Name, request.Price, request.DurationDays, request.Grants, request.SortOrder);
			await _unitOfWork.Featured.AddPlanAsync(plan, cancellationToken);
			action = "featured.plan.create";
		}

		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, action, "FeaturedPlan", plan.Id.ToString(), plan.Name), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return plan.Id;
	}
}
