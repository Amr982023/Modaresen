using FluentValidation;

namespace Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;

public class GetTeacherBySlugQueryValidator : AbstractValidator<GetTeacherBySlugQuery>
{
    public GetTeacherBySlugQueryValidator()
    {
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(120);
    }
}
