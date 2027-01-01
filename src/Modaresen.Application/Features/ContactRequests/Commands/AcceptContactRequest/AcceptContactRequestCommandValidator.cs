using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;

public class AcceptContactRequestCommandValidator : AbstractValidator<AcceptContactRequestCommand>
{
	public AcceptContactRequestCommandValidator()
	{
		DefaultValidatorExtensions.NotEmpty<AcceptContactRequestCommand, Guid>((IRuleBuilder<AcceptContactRequestCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<AcceptContactRequestCommand, Guid>>)((AcceptContactRequestCommand x) => x.ContactRequestId)));
		DefaultValidatorExtensions.NotEmpty<AcceptContactRequestCommand, Guid>((IRuleBuilder<AcceptContactRequestCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<AcceptContactRequestCommand, Guid>>)((AcceptContactRequestCommand x) => x.TeacherAccountId)));
	}
}
