using System;
using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.UpdateMyTeacherProfile;

public record UpdateMyTeacherProfileCommand(
	Guid AccountId,
	string Headline,
	string Bio,
	int YearsExperience,
	bool AvailableNow,
	int HomeAreaId,
	string? PhotoUrl) : IRequest<Unit>, IBaseRequest;
