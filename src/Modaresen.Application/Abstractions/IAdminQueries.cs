using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Abstractions;

public interface IAdminQueries
{
	Task<AdminOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task<PagedResult<AdminTeacherRowDto>> GetTeachersAsync(AdminTeacherFilter filter, CancellationToken cancellationToken = default(CancellationToken));

	Task<AdminTeacherDetailDto?> GetTeacherAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<PagedResult<AdminReviewRowDto>> GetReviewsAsync(string? q, int page, int pageSize, CancellationToken cancellationToken = default(CancellationToken));

	Task<PagedResult<AdminRequestRowDto>> GetRequestsAsync(string? status, string? q, int page, int pageSize, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<AdminFeeRowDto>> GetFeesAsync(string? period, string? status, string? q, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<AdminFeePeriodDto>> GetFeePeriodsAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<AdminBlockedIpDto>> GetBlockedIpsAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<AdminAuditRowDto>> GetAuditAsync(int take, CancellationToken cancellationToken = default(CancellationToken));

	Task<AdminLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default(CancellationToken));
}
