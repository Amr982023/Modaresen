using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;

public class ConfirmInteractionCommandValidator : AbstractValidator<ConfirmInteractionCommand>
{
	public ConfirmInteractionCommandValidator()
	{
		DefaultValidatorExtensions.NotEmpty<ConfirmInteractionCommand, Guid>((IRuleBuilder<ConfirmInteractionCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<ConfirmInteractionCommand, Guid>>)((ConfirmInteractionCommand x) => x.ContactRequestId)));
		DefaultValidatorExtensions.NotEmpty<ConfirmInteractionCommand, Guid>((IRuleBuilder<ConfirmInteractionCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<ConfirmInteractionCommand, Guid>>)((ConfirmInteractionCommand x) => x.StudentAccountId)));
	}
}
