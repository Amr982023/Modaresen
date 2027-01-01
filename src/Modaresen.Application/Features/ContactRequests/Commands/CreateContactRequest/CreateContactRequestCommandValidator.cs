using FluentValidation;

namespace Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;

public class CreateContactRequestCommandValidator : AbstractValidator<CreateContactRequestCommand>
{
    public CreateContactRequestCommandValidator()
    {
        RuleFor(x => x.TeacherSlug).NotEmpty().MaximumLength(120);
        RuleFor(x => x.StudentUserId).NotEmpty();
        RuleFor(x => x.StudentName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.SubjectId).GreaterThan(0);
        RuleFor(x => x.GradeId).GreaterThan(0);
        RuleFor(x => x.AreaId).GreaterThan(0);
        RuleFor(x => x.Mode).IsInEnum();
    }
}
