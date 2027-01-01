using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Reviews.Commands.CreateReview;

public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
	public CreateReviewCommandValidator()
	{
		DefaultValidatorExtensions.NotEmpty<CreateReviewCommand, Guid>((IRuleBuilder<CreateReviewCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<CreateReviewCommand, Guid>>)((CreateReviewCommand x) => x.ContactRequestId)));
		DefaultValidatorExtensions.NotEmpty<CreateReviewCommand, Guid>((IRuleBuilder<CreateReviewCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<CreateReviewCommand, Guid>>)((CreateReviewCommand x) => x.StudentAccountId)));
		DefaultValidatorExtensions.InclusiveBetween<CreateReviewCommand, int>((IRuleBuilder<CreateReviewCommand, int>)(object)base.RuleFor<int>((Expression<Func<CreateReviewCommand, int>>)((CreateReviewCommand x) => x.Score)), 1, 5);
		DefaultValidatorExtensions.MaximumLength<CreateReviewCommand>((IRuleBuilder<CreateReviewCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateReviewCommand, string>((IRuleBuilder<CreateReviewCommand, string>)(object)base.RuleFor<string>((Expression<Func<CreateReviewCommand, string>>)((CreateReviewCommand x) => x.Text))), 1000);
	}
}
