using System;
using System.Linq.Expressions;
using FluentValidation;

namespace Modaresen.Application.Features.Admin.Commands.BlockIp;

public class BlockIpCommandValidator : AbstractValidator<BlockIpCommand>
{
	public BlockIpCommandValidator()
	{
		DefaultValidatorExtensions.MaximumLength<BlockIpCommand>((IRuleBuilder<BlockIpCommand, string>)(object)DefaultValidatorExtensions.NotEmpty<BlockIpCommand, string>((IRuleBuilder<BlockIpCommand, string>)(object)base.RuleFor<string>((Expression<Func<BlockIpCommand, string>>)((BlockIpCommand x) => x.IpAddress))), 64);
	}
}
