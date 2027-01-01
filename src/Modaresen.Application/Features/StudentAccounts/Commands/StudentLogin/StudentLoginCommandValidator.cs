using System;
using System.Linq.Expressions;
using FluentValidation;
using FluentValidation.Validators;

namespace Modaresen.Application.Features.StudentAccounts.Commands.StudentLogin;

public class StudentLoginCommandValidator : AbstractValidator<StudentLoginCommand>
{
	public StudentLoginCommandValidator()
	{
		DefaultValidatorExtensions.EmailAddress<StudentLoginCommand>((IRuleBuilder<StudentLoginCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<StudentLoginCommand, string>((IRuleBuilder<StudentLoginCommand, string>)(object)base.RuleFor<string>((Expression<Func<StudentLoginCommand, string>>)((StudentLoginCommand x) => x.Email))), (EmailValidationMode)1);
		DefaultValidatorExtensions.NotEmpty<StudentLoginCommand, string>((IRuleBuilder<StudentLoginCommand, string>)(object)base.RuleFor<string>((Expression<Func<StudentLoginCommand, string>>)((StudentLoginCommand x) => x.Password)));
	}
}
