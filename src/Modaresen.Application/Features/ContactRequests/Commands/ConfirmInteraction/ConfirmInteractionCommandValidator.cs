using FluentValidation;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;

public class ConfirmInteractionCommandValidator : AbstractValidator<ConfirmInteractionCommand>
{
    public ConfirmInteractionCommandValidator()
    {
        RuleFor(x => x.ContactRequestId).NotEmpty();
        RuleFor(x => x.StudentUserId).NotEmpty();
    }
}
