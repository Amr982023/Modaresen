using System;
using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.AddTeacherVideo;

public record AddTeacherVideoCommand(Guid AccountId, string Url, string? Title) : IRequest<string>, IBaseRequest;
