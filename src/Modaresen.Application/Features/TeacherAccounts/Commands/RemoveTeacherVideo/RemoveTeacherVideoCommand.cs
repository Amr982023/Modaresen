using System;
using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.RemoveTeacherVideo;

public record RemoveTeacherVideoCommand(Guid VideoId, Guid? AccountId, string? AdminEmail) : IRequest<Unit>, IBaseRequest;
