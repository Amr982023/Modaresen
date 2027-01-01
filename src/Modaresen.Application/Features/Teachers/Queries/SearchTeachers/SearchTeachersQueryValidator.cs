using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

public class SearchTeachersQueryValidator : AbstractValidator<SearchTeachersQuery>
{
	public SearchTeachersQueryValidator()
	{
		DefaultValidatorExtensions.GreaterThan<SearchTeachersQuery, int>((IRuleBuilder<SearchTeachersQuery, int>)(object)base.RuleFor<int>((Expression<Func<SearchTeachersQuery, int>>)((SearchTeachersQuery x) => x.Page)), 0);
		DefaultValidatorExtensions.InclusiveBetween<SearchTeachersQuery, int>((IRuleBuilder<SearchTeachersQuery, int>)(object)base.RuleFor<int>((Expression<Func<SearchTeachersQuery, int>>)((SearchTeachersQuery x) => x.PageSize)), 1, 50);
		DefaultValidatorOptions.When<SearchTeachersQuery, decimal?>(DefaultValidatorExtensions.GreaterThan<SearchTeachersQuery, decimal>((IRuleBuilder<SearchTeachersQuery, decimal?>)(object)base.RuleFor<decimal?>((Expression<Func<SearchTeachersQuery, decimal?>>)((SearchTeachersQuery x) => x.MaxPrice)), 0m), (Func<SearchTeachersQuery, bool>)((SearchTeachersQuery x) => x.MaxPrice.HasValue), (ApplyConditionTo)0);
		DefaultValidatorOptions.WithMessage<SearchTeachersQuery, string>(DefaultValidatorExtensions.Must<SearchTeachersQuery, string>((IRuleBuilder<SearchTeachersQuery, string>)(object)base.RuleFor<string>((Expression<Func<SearchTeachersQuery, string>>)((SearchTeachersQuery x) => x.Sort)), (Func<string, bool>)delegate(string s)
		{
			switch (s)
			{
			case "rating":
			case "price_asc":
			case "price_desc":
				return true;
			default:
				return false;
			}
		}), "sort must be rating, price_asc or price_desc");
	}
}
