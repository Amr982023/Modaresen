using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Admin.Commands.CreateTeacher;

public class CreateTeacherCommandValidator : AbstractValidator<CreateTeacherCommand>
{
	public CreateTeacherCommandValidator()
	{
		DefaultValidatorExtensions.MaximumLength<CreateTeacherCommand>((IRuleBuilder<CreateTeacherCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateTeacherCommand, string>((IRuleBuilder<CreateTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<CreateTeacherCommand, string>>)((CreateTeacherCommand x) => x.Name))), 200);
		DefaultValidatorExtensions.MaximumLength<CreateTeacherCommand>((IRuleBuilder<CreateTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<CreateTeacherCommand, string>>)((CreateTeacherCommand x) => x.Headline)), 200);
		DefaultValidatorExtensions.GreaterThanOrEqualTo<CreateTeacherCommand, int>((IRuleBuilder<CreateTeacherCommand, int>)(object)base.RuleFor<int>((Expression<Func<CreateTeacherCommand, int>>)((CreateTeacherCommand x) => x.YearsExperience)), 0);
		DefaultValidatorExtensions.GreaterThan<CreateTeacherCommand, int>((IRuleBuilder<CreateTeacherCommand, int>)(object)base.RuleFor<int>((Expression<Func<CreateTeacherCommand, int>>)((CreateTeacherCommand x) => x.HomeAreaId)), 0);
	}
}
