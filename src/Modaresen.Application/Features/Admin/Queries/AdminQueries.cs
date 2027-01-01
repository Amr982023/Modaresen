using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries;

// Read models only: each handler forwards to the dashboard projection, so no entity is tracked.

public record GetAdminOverviewQuery : IRequest<AdminOverviewDto>;

public class GetAdminOverviewQueryHandler : IRequestHandler<GetAdminOverviewQuery, AdminOverviewDto>
{
    private readonly IAdminQueries _queries;
    public GetAdminOverviewQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<AdminOverviewDto> Handle(GetAdminOverviewQuery request, CancellationToken cancellationToken) =>
        _queries.GetOverviewAsync(cancellationToken);
}

public record GetAdminTeachersQuery(AdminTeacherFilter Filter) : IRequest<PagedResult<AdminTeacherRowDto>>;

public class GetAdminTeachersQueryHandler : IRequestHandler<GetAdminTeachersQuery, PagedResult<AdminTeacherRowDto>>
{
    private readonly IAdminQueries _queries;
    public GetAdminTeachersQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<PagedResult<AdminTeacherRowDto>> Handle(GetAdminTeachersQuery request, CancellationToken cancellationToken) =>
        _queries.GetTeachersAsync(request.Filter, cancellationToken);
}

public record GetAdminTeacherQuery(Guid Id) : IRequest<AdminTeacherDetailDto?>;

public class GetAdminTeacherQueryHandler : IRequestHandler<GetAdminTeacherQuery, AdminTeacherDetailDto?>
{
    private readonly IAdminQueries _queries;
    public GetAdminTeacherQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<AdminTeacherDetailDto?> Handle(GetAdminTeacherQuery request, CancellationToken cancellationToken) =>
        _queries.GetTeacherAsync(request.Id, cancellationToken);
}

public record GetAdminReviewsQuery(string? Q, int Page, int PageSize) : IRequest<PagedResult<AdminReviewRowDto>>;

public class GetAdminReviewsQueryHandler : IRequestHandler<GetAdminReviewsQuery, PagedResult<AdminReviewRowDto>>
{
    private readonly IAdminQueries _queries;
    public GetAdminReviewsQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<PagedResult<AdminReviewRowDto>> Handle(GetAdminReviewsQuery request, CancellationToken cancellationToken) =>
        _queries.GetReviewsAsync(request.Q, request.Page, request.PageSize, cancellationToken);
}

public record GetAdminRequestsQuery(string? Status, string? Q, int Page, int PageSize) : IRequest<PagedResult<AdminRequestRowDto>>;

public class GetAdminRequestsQueryHandler : IRequestHandler<GetAdminRequestsQuery, PagedResult<AdminRequestRowDto>>
{
    private readonly IAdminQueries _queries;
    public GetAdminRequestsQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<PagedResult<AdminRequestRowDto>> Handle(GetAdminRequestsQuery request, CancellationToken cancellationToken) =>
        _queries.GetRequestsAsync(request.Status, request.Q, request.Page, request.PageSize, cancellationToken);
}

public record GetAdminFeesQuery(string? Period, string? Status, string? Q) : IRequest<IReadOnlyList<AdminFeeRowDto>>;

public class GetAdminFeesQueryHandler : IRequestHandler<GetAdminFeesQuery, IReadOnlyList<AdminFeeRowDto>>
{
    private readonly IAdminQueries _queries;
    public GetAdminFeesQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<IReadOnlyList<AdminFeeRowDto>> Handle(GetAdminFeesQuery request, CancellationToken cancellationToken) =>
        _queries.GetFeesAsync(request.Period, request.Status, request.Q, cancellationToken);
}

public record GetAdminFeePeriodsQuery : IRequest<IReadOnlyList<AdminFeePeriodDto>>;

public class GetAdminFeePeriodsQueryHandler : IRequestHandler<GetAdminFeePeriodsQuery, IReadOnlyList<AdminFeePeriodDto>>
{
    private readonly IAdminQueries _queries;
    public GetAdminFeePeriodsQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<IReadOnlyList<AdminFeePeriodDto>> Handle(GetAdminFeePeriodsQuery request, CancellationToken cancellationToken) =>
        _queries.GetFeePeriodsAsync(cancellationToken);
}

public record GetAdminBlockedIpsQuery : IRequest<IReadOnlyList<AdminBlockedIpDto>>;

public class GetAdminBlockedIpsQueryHandler : IRequestHandler<GetAdminBlockedIpsQuery, IReadOnlyList<AdminBlockedIpDto>>
{
    private readonly IAdminQueries _queries;
    public GetAdminBlockedIpsQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<IReadOnlyList<AdminBlockedIpDto>> Handle(GetAdminBlockedIpsQuery request, CancellationToken cancellationToken) =>
        _queries.GetBlockedIpsAsync(cancellationToken);
}

public record GetAdminAuditQuery(int Take) : IRequest<IReadOnlyList<AdminAuditRowDto>>;

public class GetAdminAuditQueryHandler : IRequestHandler<GetAdminAuditQuery, IReadOnlyList<AdminAuditRowDto>>
{
    private readonly IAdminQueries _queries;
    public GetAdminAuditQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<IReadOnlyList<AdminAuditRowDto>> Handle(GetAdminAuditQuery request, CancellationToken cancellationToken) =>
        _queries.GetAuditAsync(request.Take, cancellationToken);
}

public record GetAdminLookupsQuery : IRequest<AdminLookupsDto>;

public class GetAdminLookupsQueryHandler : IRequestHandler<GetAdminLookupsQuery, AdminLookupsDto>
{
    private readonly IAdminQueries _queries;
    public GetAdminLookupsQueryHandler(IAdminQueries queries) => _queries = queries;
    public Task<AdminLookupsDto> Handle(GetAdminLookupsQuery request, CancellationToken cancellationToken) =>
        _queries.GetLookupsAsync(cancellationToken);
}
