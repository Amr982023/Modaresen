using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Abstractions;

/// <summary>
/// The dashboard's read side: projections straight from the database, no entity loading.
/// Writes stay in command handlers behind the unit of work.
/// </summary>
public interface IAdminQueries
{
    Task<AdminOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<AdminTeacherRowDto>> GetTeachersAsync(AdminTeacherFilter filter, CancellationToken cancellationToken = default);
    Task<AdminTeacherDetailDto?> GetTeacherAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<AdminReviewRowDto>> GetReviewsAsync(string? q, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<AdminRequestRowDto>> GetRequestsAsync(string? status, string? q, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminFeeRowDto>> GetFeesAsync(string? period, string? status, string? q, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminFeePeriodDto>> GetFeePeriodsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminBlockedIpDto>> GetBlockedIpsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAuditRowDto>> GetAuditAsync(int take, CancellationToken cancellationToken = default);
    Task<AdminLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default);
}
