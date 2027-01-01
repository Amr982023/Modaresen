using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.UpdateTeacher;

public record UpdateTeacherCommand(Guid Id, string Name, string Headline, string Bio, int YearsExperience, bool AvailableNow, int HomeAreaId, string AdminEmail) : IRequest<Unit>, IBaseRequest;
