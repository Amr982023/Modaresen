using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Modaresen.Application.Common.Behaviours;
using Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;
using Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;
using Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;
using Modaresen.Application.Features.Reviews.Commands.CreateReview;
using Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;
using Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

namespace Modaresen.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        services.AddTransient<IValidator<SearchTeachersQuery>, SearchTeachersQueryValidator>();
        services.AddTransient<IValidator<GetTeacherBySlugQuery>, GetTeacherBySlugQueryValidator>();
        services.AddTransient<IValidator<CreateContactRequestCommand>, CreateContactRequestCommandValidator>();
        services.AddTransient<IValidator<AcceptContactRequestCommand>, AcceptContactRequestCommandValidator>();
        services.AddTransient<IValidator<ConfirmInteractionCommand>, ConfirmInteractionCommandValidator>();
        services.AddTransient<IValidator<CreateReviewCommand>, CreateReviewCommandValidator>();

        return services;
    }
}
