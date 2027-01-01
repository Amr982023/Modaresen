using System;
using System.Linq.Expressions;
using FluentValidation;
using FluentValidation.Validators;

namespace Modaresen.Application.Features.StudentAccounts.Commands.RegisterStudent;

public class RegisterStudentCommandValidator : AbstractValidator<RegisterStudentCommand>
{
	public RegisterStudentCommandValidator()
	{
		DefaultValidatorExtensions.MaximumLength<RegisterStudentCommand>((IRuleBuilder<RegisterStudentCommand, string>)(object)DefaultValidatorExtensions.EmailAddress<RegisterStudentCommand>((IRuleBuilder<RegisterStudentCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<RegisterStudentCommand, string>((IRuleBuilder<RegisterStudentCommand, string>)(object)base.RuleFor<string>((Expression<Func<RegisterStudentCommand, string>>)((RegisterStudentCommand x) => x.Email))), (EmailValidationMode)1), 200);
		DefaultValidatorExtensions.MaximumLength<RegisterStudentCommand>((IRuleBuilder<RegisterStudentCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<RegisterStudentCommand, string>((IRuleBuilder<RegisterStudentCommand, string>)(object)base.RuleFor<string>((Expression<Func<RegisterStudentCommand, string>>)((RegisterStudentCommand x) => x.DisplayName))), 120);
		DefaultValidatorExtensions.MaximumLength<RegisterStudentCommand>((IRuleBuilder<RegisterStudentCommand, string>)(object)DefaultValidatorExtensions.MinimumLength<RegisterStudentCommand>((IRuleBuilder<RegisterStudentCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<RegisterStudentCommand, string>((IRuleBuilder<RegisterStudentCommand, string>)(object)base.RuleFor<string>((Expression<Func<RegisterStudentCommand, string>>)((RegisterStudentCommand x) => x.Password))), 8), 100);
	}
}
