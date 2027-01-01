using FluentValidation;

namespace Modaresen.Application.Features.Reviews.Commands.CreateReview;

public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(x => x.ContactRequestId).NotEmpty();
        RuleFor(x => x.StudentUserId).NotEmpty();
        RuleFor(x => x.Score).InclusiveBetween(1, 5);
        RuleFor(x => x.Text).NotEmpty().MaximumLength(1000);
    }
}
