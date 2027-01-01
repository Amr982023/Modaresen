using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Admin.Commands.MarkFeeStatus;

public class MarkFeeStatusCommandValidator : AbstractValidator<MarkFeeStatusCommand>
{
	public MarkFeeStatusCommandValidator()
	{
		DefaultValidatorExtensions.NotEmpty<MarkFeeStatusCommand, Guid>((IRuleBuilder<MarkFeeStatusCommand, Guid>)(object)base.RuleFor<Guid>((Expression<Func<MarkFeeStatusCommand, Guid>>)((MarkFeeStatusCommand x) => x.FeeId)));
		DefaultValidatorExtensions.NotEmpty<MarkFeeStatusCommand, string>((IRuleBuilder<MarkFeeStatusCommand, string>)(object)base.RuleFor<string>((Expression<Func<MarkFeeStatusCommand, string>>)((MarkFeeStatusCommand x) => x.Status)));
	}
}
