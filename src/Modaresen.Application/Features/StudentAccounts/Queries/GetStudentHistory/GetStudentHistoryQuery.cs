using System;
using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Queries.GetStudentHistory;

public record GetStudentHistoryQuery(Guid StudentAccountId) : IRequest<StudentHistoryDto?>, IBaseRequest;
