using System;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Modaresen.Application.Common.Behaviours;
using Modaresen.Application.Features.Admin.Commands.AdminLogin;
using Modaresen.Application.Features.Admin.Commands.ApplyFee;
using Modaresen.Application.Features.Admin.Commands.BlockIp;
using Modaresen.Application.Features.Admin.Commands.CreateTeacher;
using Modaresen.Application.Features.Admin.Commands.MarkFeeStatus;
using Modaresen.Application.Features.Admin.Commands.RejectTeacher;
using Modaresen.Application.Features.Admin.Commands.UpdateTeacher;
using Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;
using Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;
using Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;
using Modaresen.Application.Features.Reviews.Commands.CreateReview;
using Modaresen.Application.Features.StudentAccounts.Commands.RegisterStudent;
using Modaresen.Application.Features.StudentAccounts.Commands.StudentLogin;
using Modaresen.Application.Features.TeacherAccounts.Commands.RegisterTeacher;
using Modaresen.Application.Features.TeacherAccounts.Commands.TeacherLogin;
using Modaresen.Application.Features.TeacherAccounts.Commands.UpdateTeacherSettings;
using Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;
using Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

namespace Modaresen.Application;

public static class DependencyInjection
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		ServiceCollectionExtensions.AddMediatR(services, (Action<MediatRServiceConfiguration>)delegate(MediatRServiceConfiguration cfg)
		{
			cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
		});
		services.AddTransient(typeof(IPipelineBehavior<, >), typeof(LoggingBehaviour<, >));
		services.AddTransient(typeof(IPipelineBehavior<, >), typeof(ValidationBehaviour<, >));
		services.AddTransient<IValidator<SearchTeachersQuery>, SearchTeachersQueryValidator>();
		services.AddTransient<IValidator<GetTeacherBySlugQuery>, GetTeacherBySlugQueryValidator>();
		services.AddTransient<IValidator<CreateContactRequestCommand>, CreateContactRequestCommandValidator>();
		services.AddTransient<IValidator<AcceptContactRequestCommand>, AcceptContactRequestCommandValidator>();
		services.AddTransient<IValidator<ConfirmInteractionCommand>, ConfirmInteractionCommandValidator>();
		services.AddTransient<IValidator<CreateReviewCommand>, CreateReviewCommandValidator>();
		services.AddTransient<IValidator<AdminLoginCommand>, AdminLoginCommandValidator>();
		services.AddTransient<IValidator<CreateTeacherCommand>, CreateTeacherCommandValidator>();
		services.AddTransient<IValidator<UpdateTeacherCommand>, UpdateTeacherCommandValidator>();
		services.AddTransient<IValidator<ApplyFeeCommand>, ApplyFeeCommandValidator>();
		services.AddTransient<IValidator<MarkFeeStatusCommand>, MarkFeeStatusCommandValidator>();
		services.AddTransient<IValidator<BlockIpCommand>, BlockIpCommandValidator>();
		services.AddTransient<IValidator<RegisterTeacherCommand>, RegisterTeacherCommandValidator>();
		services.AddTransient<IValidator<TeacherLoginCommand>, TeacherLoginCommandValidator>();
		services.AddTransient<IValidator<UpdateTeacherSettingsCommand>, UpdateTeacherSettingsCommandValidator>();
		services.AddTransient<IValidator<RejectTeacherCommand>, RejectTeacherCommandValidator>();
		services.AddTransient<IValidator<RegisterStudentCommand>, RegisterStudentCommandValidator>();
		services.AddTransient<IValidator<StudentLoginCommand>, StudentLoginCommandValidator>();
		return services;
	}
}
