using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Admin.Commands.ApplyFee;

public class ApplyFeeCommandValidator : AbstractValidator<ApplyFeeCommand>
{
	public ApplyFeeCommandValidator()
	{
		DefaultValidatorExtensions.MaximumLength<ApplyFeeCommand>((IRuleBuilder<ApplyFeeCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<ApplyFeeCommand, string>((IRuleBuilder<ApplyFeeCommand, string>)(object)base.RuleFor<string>((Expression<Func<ApplyFeeCommand, string>>)((ApplyFeeCommand x) => x.Period))), 20);
		DefaultValidatorExtensions.LessThan<ApplyFeeCommand, decimal>((IRuleBuilder<ApplyFeeCommand, decimal>)(object)DefaultValidatorExtensions.GreaterThan<ApplyFeeCommand, decimal>((IRuleBuilder<ApplyFeeCommand, decimal>)(object)base.RuleFor<decimal>((Expression<Func<ApplyFeeCommand, decimal>>)((ApplyFeeCommand x) => x.Amount)), 0m), 100000m);
	}
}
