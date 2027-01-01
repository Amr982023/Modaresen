using FluentValidation;

namespace Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;

public class AcceptContactRequestCommandValidator : AbstractValidator<AcceptContactRequestCommand>
{
    public AcceptContactRequestCommandValidator()
    {
        RuleFor(x => x.ContactRequestId).NotEmpty();
        RuleFor(x => x.TeacherUserId).NotEmpty();
    }
}
