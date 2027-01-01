using System;
using System.Linq.Expressions;
using FluentValidation;
using FluentValidation.Validators;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.RegisterTeacher;

public class RegisterTeacherCommandValidator : AbstractValidator<RegisterTeacherCommand>
{
	public RegisterTeacherCommandValidator()
	{
		DefaultValidatorExtensions.MaximumLength<RegisterTeacherCommand>((IRuleBuilder<RegisterTeacherCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<RegisterTeacherCommand, string>((IRuleBuilder<RegisterTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<RegisterTeacherCommand, string>>)((RegisterTeacherCommand x) => x.Name))), 200);
		DefaultValidatorExtensions.MaximumLength<RegisterTeacherCommand>((IRuleBuilder<RegisterTeacherCommand, string>)(object)DefaultValidatorExtensions.EmailAddress<RegisterTeacherCommand>((IRuleBuilder<RegisterTeacherCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<RegisterTeacherCommand, string>((IRuleBuilder<RegisterTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<RegisterTeacherCommand, string>>)((RegisterTeacherCommand x) => x.Email))), (EmailValidationMode)1), 200);
		DefaultValidatorExtensions.MaximumLength<RegisterTeacherCommand>((IRuleBuilder<RegisterTeacherCommand, string>)(object)DefaultValidatorExtensions.MinimumLength<RegisterTeacherCommand>((IRuleBuilder<RegisterTeacherCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<RegisterTeacherCommand, string>((IRuleBuilder<RegisterTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<RegisterTeacherCommand, string>>)((RegisterTeacherCommand x) => x.Password))), 8), 100);
		DefaultValidatorOptions.WithMessage<RegisterTeacherCommand, string>(DefaultValidatorExtensions.Matches<RegisterTeacherCommand>((IRuleBuilder<RegisterTeacherCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<RegisterTeacherCommand, string>((IRuleBuilder<RegisterTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<RegisterTeacherCommand, string>>)((RegisterTeacherCommand x) => x.Phone))), "^[0-9+\\s-]{8,20}$"), "رقم الموبايل غير صحيح");
		DefaultValidatorExtensions.MaximumLength<RegisterTeacherCommand>((IRuleBuilder<RegisterTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<RegisterTeacherCommand, string>>)((RegisterTeacherCommand x) => x.Headline)), 200);
		DefaultValidatorExtensions.GreaterThan<RegisterTeacherCommand, int>((IRuleBuilder<RegisterTeacherCommand, int>)(object)base.RuleFor<int>((Expression<Func<RegisterTeacherCommand, int>>)((RegisterTeacherCommand x) => x.HomeAreaId)), 0);
	}
}
