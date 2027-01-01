using FluentValidation;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.SetMyTeacherPrice;

public class SetMyTeacherPriceCommandValidator : AbstractValidator<SetMyTeacherPriceCommand>
{
	public SetMyTeacherPriceCommandValidator()
	{
		RuleFor(x => x.AccountId).NotEmpty();
		RuleFor(x => x.SubjectId).GreaterThan(0);
		RuleFor(x => x.GradeId).GreaterThan(0);
		RuleFor(x => x.AreaId).GreaterThan(0);
		RuleFor(x => x.Mode).InclusiveBetween(1, 2).WithMessage("طريقة الحصة تكون حضوري أو أونلاين");
		RuleFor(x => x.PricePerHour).GreaterThan(0).WithMessage("السعر لازم يكون أكبر من صفر")
			.LessThanOrEqualTo(5000).WithMessage("السعر كبير بشكل غير معقول");
	}
}
