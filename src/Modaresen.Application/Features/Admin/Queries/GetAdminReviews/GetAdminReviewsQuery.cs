using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminReviews;

public record GetAdminReviewsQuery(string? Q, int Page, int PageSize) : IRequest<PagedResult<AdminReviewRowDto>>, IBaseRequest;
