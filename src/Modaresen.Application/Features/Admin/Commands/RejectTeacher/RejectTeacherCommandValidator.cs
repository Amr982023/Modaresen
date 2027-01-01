using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Admin.Commands.RejectTeacher;

public class RejectTeacherCommandValidator : AbstractValidator<RejectTeacherCommand>
{
	public RejectTeacherCommandValidator()
	{
		DefaultValidatorExtensions.NotEmpty<RejectTeacherCommand, Guid>((IRuleBuilder<RejectTeacherCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<RejectTeacherCommand, Guid>>)((RejectTeacherCommand x) => x.Id)));
		DefaultValidatorOptions.WithMessage<RejectTeacherCommand, string>(DefaultValidatorExtensions.MaximumLength<RejectTeacherCommand>((IRuleBuilder<RejectTeacherCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<RejectTeacherCommand, string>((IRuleBuilder<RejectTeacherCommand, string>)(object)base.RuleFor<string>((Expression<Func<RejectTeacherCommand, string>>)((RejectTeacherCommand x) => x.Reason))), 500), "لازم تكتب سبب الرفض علشان المدرس يعرفه");
	}
}
