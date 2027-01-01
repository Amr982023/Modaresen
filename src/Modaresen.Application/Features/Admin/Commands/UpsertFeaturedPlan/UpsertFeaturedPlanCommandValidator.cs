using FluentValidation;

namespace Modaresen.Application.Features.Admin.Commands.UpsertFeaturedPlan;

public class UpsertFeaturedPlanCommandValidator : AbstractValidator<UpsertFeaturedPlanCommand>
{
	public UpsertFeaturedPlanCommandValidator()
	{
		RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
		RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
		RuleFor(x => x.DurationDays).InclusiveBetween(1, 3650);
		RuleFor(x => x.Grants).MaximumLength(500);
		RuleFor(x => x.AdminEmail).NotEmpty();
	}
}
