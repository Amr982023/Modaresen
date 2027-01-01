using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;

public class GetTeacherBySlugQueryValidator : AbstractValidator<GetTeacherBySlugQuery>
{
	public GetTeacherBySlugQueryValidator()
	{
		DefaultValidatorExtensions.MaximumLength<GetTeacherBySlugQuery>((IRuleBuilder<GetTeacherBySlugQuery, string>)(object)DefaultValidatorExtensions.NotEmpty<GetTeacherBySlugQuery, string>((IRuleBuilder<GetTeacherBySlugQuery, string>)(object)base.RuleFor<string>((Expression<Func<GetTeacherBySlugQuery, string>>)((GetTeacherBySlugQuery x) => x.Slug))), 120);
	}
}
