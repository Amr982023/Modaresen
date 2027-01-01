using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Admin.Commands.UpdateTeacher;

public class UpdateTeacherCommandValidator : AbstractValidator<UpdateTeacherCommand>
{
	public UpdateTeacherCommandValidator()
	{
		DefaultValidatorExtensions.NotEmpty<UpdateTeacherCommand, Guid>((IRuleBuilder<UpdateTeacherCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<UpdateTeacherCommand, Guid>>)((UpdateTeacherCommand x) => x.Id)));
		DefaultValidatorExtensions.MaximumLength<UpdateTeacherCommand>((IRuleBuilder<UpdateTeacherCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateTeacherCommand, string>((IRuleBuilder<UpdateTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<UpdateTeacherCommand, string>>)((UpdateTeacherCommand x) => x.Name))), 200);
		DefaultValidatorExtensions.MaximumLength<UpdateTeacherCommand>((IRuleBuilder<UpdateTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<UpdateTeacherCommand, string>>)((UpdateTeacherCommand x) => x.Headline)), 200);
		DefaultValidatorExtensions.GreaterThanOrEqualTo<UpdateTeacherCommand, int>((IRuleBuilder<UpdateTeacherCommand, int>)(object)base.RuleFor<int>((Expression<Func<UpdateTeacherCommand, int>>)((UpdateTeacherCommand x) => x.YearsExperience)), 0);
	}
}
