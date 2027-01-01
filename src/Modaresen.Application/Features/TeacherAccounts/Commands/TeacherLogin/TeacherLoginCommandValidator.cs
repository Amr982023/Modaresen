using System;
using System.Linq.Expressions;
using FluentValidation;
using FluentValidation.Validators;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.TeacherLogin;

public class TeacherLoginCommandValidator : AbstractValidator<TeacherLoginCommand>
{
	public TeacherLoginCommandValidator()
	{
		DefaultValidatorExtensions.EmailAddress<TeacherLoginCommand>((IRuleBuilder<TeacherLoginCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<TeacherLoginCommand, string>((IRuleBuilder<TeacherLoginCommand, string>)(object)base.RuleFor<string>((Expression<Func<TeacherLoginCommand, string>>)((TeacherLoginCommand x) => x.Email))), (EmailValidationMode)1);
		DefaultValidatorExtensions.NotEmpty<TeacherLoginCommand, string>((IRuleBuilder<TeacherLoginCommand, string>)(object)base.RuleFor<string>((Expression<Func<TeacherLoginCommand, string>>)((TeacherLoginCommand x) => x.Password)));
	}
}
