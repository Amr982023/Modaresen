using FluentValidation;

namespace Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

public class SearchTeachersQueryValidator : AbstractValidator<SearchTeachersQuery>
{
    public SearchTeachersQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
        RuleFor(x => x.MaxPrice).GreaterThan(0).When(x => x.MaxPrice.HasValue);
        RuleFor(x => x.Sort).Must(s => s is "rating" or "price_asc" or "price_desc")
            .WithMessage("sort must be rating, price_asc or price_desc");
    }
}
