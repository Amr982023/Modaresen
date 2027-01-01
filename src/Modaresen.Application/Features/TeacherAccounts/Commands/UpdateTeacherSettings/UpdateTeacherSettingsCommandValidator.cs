using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.UpdateTeacherSettings;

public class UpdateTeacherSettingsCommandValidator : AbstractValidator<UpdateTeacherSettingsCommand>
{
	public UpdateTeacherSettingsCommandValidator()
	{
		DefaultValidatorExtensions.NotEmpty<UpdateTeacherSettingsCommand, Guid>((IRuleBuilder<UpdateTeacherSettingsCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<UpdateTeacherSettingsCommand, Guid>>)((UpdateTeacherSettingsCommand x) => x.AccountId)));
		DefaultValidatorExtensions.Matches<UpdateTeacherSettingsCommand>((IRuleBuilder<UpdateTeacherSettingsCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateTeacherSettingsCommand, string>((IRuleBuilder<UpdateTeacherSettingsCommand, string>)(object)base.RuleFor<string>((Expression<Func<UpdateTeacherSettingsCommand, string>>)((UpdateTeacherSettingsCommand x) => x.Phone))), "^[0-9+\\s-]{8,20}$");
		DefaultValidatorExtensions.NotEmpty<UpdateTeacherSettingsCommand, string>((IRuleBuilder<UpdateTeacherSettingsCommand, string>)(object)base.RuleFor<string>((Expression<Func<UpdateTeacherSettingsCommand, string>>)((UpdateTeacherSettingsCommand x) => x.PhoneVisibility)));
	}
}
