using FluentValidation;

namespace Modaresen.Application.Features.Featured.Commands.RequestFeaturedSubscription;

public class RequestFeaturedSubscriptionCommandValidator : AbstractValidator<RequestFeaturedSubscriptionCommand>
{
	public RequestFeaturedSubscriptionCommandValidator()
	{
		RuleFor(x => x.AccountId).NotEmpty();
		RuleFor(x => x.PlanId).NotEmpty();
		RuleFor(x => x.PaymentReference).NotEmpty().WithMessage("اكتب رقم عملية فودافون كاش")
			.MaximumLength(120);
	}
}
