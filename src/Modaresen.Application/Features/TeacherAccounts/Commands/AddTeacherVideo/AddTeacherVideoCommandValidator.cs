using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.AddTeacherVideo;

public class AddTeacherVideoCommandValidator : AbstractValidator<AddTeacherVideoCommand>
{
	public AddTeacherVideoCommandValidator()
	{
		DefaultValidatorExtensions.MaximumLength<AddTeacherVideoCommand>((IRuleBuilder<AddTeacherVideoCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<AddTeacherVideoCommand, string>((IRuleBuilder<AddTeacherVideoCommand, string>)(object)base.RuleFor<string>((Expression<Func<AddTeacherVideoCommand, string>>)((AddTeacherVideoCommand x) => x.Url))), 300);
		DefaultValidatorExtensions.MaximumLength<AddTeacherVideoCommand>((IRuleBuilder<AddTeacherVideoCommand, string>)(object)base.RuleFor<string>((Expression<Func<AddTeacherVideoCommand, string>>)((AddTeacherVideoCommand x) => x.Title)), 200);
	}
}
