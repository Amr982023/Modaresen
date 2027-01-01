using System;
using System.Linq.Expressions;
using FluentValidation;
using FluentValidation.Validators;

namespace Modaresen.Application.Features.Admin.Commands.AdminLogin;

public class AdminLoginCommandValidator : AbstractValidator<AdminLoginCommand>
{
	public AdminLoginCommandValidator()
	{
		DefaultValidatorExtensions.EmailAddress<AdminLoginCommand>((IRuleBuilder<AdminLoginCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<AdminLoginCommand, string>((IRuleBuilder<AdminLoginCommand, string>)(object)base.RuleFor<string>((Expression<Func<AdminLoginCommand, string>>)((AdminLoginCommand x) => x.Email))), (EmailValidationMode)1);
		DefaultValidatorExtensions.MinimumLength<AdminLoginCommand>((IRuleBuilder<AdminLoginCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<AdminLoginCommand, string>((IRuleBuilder<AdminLoginCommand, string>)(object)base.RuleFor<string>((Expression<Func<AdminLoginCommand, string>>)((AdminLoginCommand x) => x.Password))), 6);
	}
}
