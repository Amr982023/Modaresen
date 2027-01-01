using FluentValidation;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.UpdateMyTeacherProfile;

public class UpdateMyTeacherProfileCommandValidator : AbstractValidator<UpdateMyTeacherProfileCommand>
{
	public UpdateMyTeacherProfileCommandValidator()
	{
		RuleFor(x => x.AccountId).NotEmpty();
		RuleFor(x => x.Headline).MaximumLength(200);
		RuleFor(x => x.Bio).MaximumLength(4000);
		RuleFor(x => x.YearsExperience).GreaterThanOrEqualTo(0).LessThanOrEqualTo(60);
		RuleFor(x => x.HomeAreaId).GreaterThan(0);
	}
}
