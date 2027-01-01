using System;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.TeacherAccounts.Queries.GetMyTeacherProfile;

public record GetMyTeacherProfileQuery(Guid AccountId) : IRequest<MyTeacherProfileDto>, IBaseRequest;
