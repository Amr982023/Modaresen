using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminRequests;

public record GetAdminRequestsQuery(string? Status, string? Q, int Page, int PageSize) : IRequest<PagedResult<AdminRequestRowDto>>, IBaseRequest;
