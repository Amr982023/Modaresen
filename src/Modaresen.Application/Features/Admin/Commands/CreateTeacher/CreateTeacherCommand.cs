using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.CreateTeacher;

public record CreateTeacherCommand(string Name, string Headline, string Bio, int YearsExperience, bool AvailableNow, int HomeAreaId, string? Slug, string? PhotoUrl, string AdminEmail) : IRequest<CreateTeacherResult>, IBaseRequest;
