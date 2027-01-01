using System;
using System.Linq.Expressions;
using FluentValidation;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;

public class CreateContactRequestCommandValidator : AbstractValidator<CreateContactRequestCommand>
{
	public CreateContactRequestCommandValidator()
	{
		DefaultValidatorExtensions.MaximumLength<CreateContactRequestCommand>((IRuleBuilder<CreateContactRequestCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateContactRequestCommand, string>((IRuleBuilder<CreateContactRequestCommand, string>)(object)base.RuleFor<string>((Expression<Func<CreateContactRequestCommand, string>>)((CreateContactRequestCommand x) => x.TeacherSlug))), 120);
		DefaultValidatorExtensions.NotEmpty<CreateContactRequestCommand, Guid>((IRuleBuilder<CreateContactRequestCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<CreateContactRequestCommand, Guid>>)((CreateContactRequestCommand x) => x.StudentAccountId)));
		DefaultValidatorExtensions.GreaterThan<CreateContactRequestCommand, int>((IRuleBuilder<CreateContactRequestCommand, int>)(object)base.RuleFor<int>((Expression<Func<CreateContactRequestCommand, int>>)((CreateContactRequestCommand x) => x.SubjectId)), 0);
		DefaultValidatorExtensions.GreaterThan<CreateContactRequestCommand, int>((IRuleBuilder<CreateContactRequestCommand, int>)(object)base.RuleFor<int>((Expression<Func<CreateContactRequestCommand, int>>)((CreateContactRequestCommand x) => x.GradeId)), 0);
		DefaultValidatorExtensions.GreaterThan<CreateContactRequestCommand, int>((IRuleBuilder<CreateContactRequestCommand, int>)(object)base.RuleFor<int>((Expression<Func<CreateContactRequestCommand, int>>)((CreateContactRequestCommand x) => x.AreaId)), 0);
		DefaultValidatorExtensions.IsInEnum<CreateContactRequestCommand, SessionMode>((IRuleBuilder<CreateContactRequestCommand, SessionMode>)(object)base.RuleFor<SessionMode>((Expression<Func<CreateContactRequestCommand, SessionMode>>)((CreateContactRequestCommand x) => x.Mode)));
	}
}
