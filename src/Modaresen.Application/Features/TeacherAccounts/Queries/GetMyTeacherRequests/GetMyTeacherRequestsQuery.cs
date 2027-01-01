using System;
using System.Collections.Generic;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.TeacherAccounts.Queries.GetMyTeacherRequests;

public record GetMyTeacherRequestsQuery(Guid AccountId) : IRequest<IReadOnlyList<MyTeacherRequestRowDto>>, IBaseRequest;
