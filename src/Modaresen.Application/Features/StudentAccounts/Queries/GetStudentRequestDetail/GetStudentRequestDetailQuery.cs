using System;
using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Queries.GetStudentRequestDetail;

public record GetStudentRequestDetailQuery(Guid StudentAccountId, Guid RequestId) : IRequest<StudentRequestDetailDto?>, IBaseRequest;
