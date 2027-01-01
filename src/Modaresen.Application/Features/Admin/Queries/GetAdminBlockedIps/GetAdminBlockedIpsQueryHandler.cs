using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminBlockedIps;

public class GetAdminBlockedIpsQueryHandler : IRequestHandler<GetAdminBlockedIpsQuery, IReadOnlyList<AdminBlockedIpDto>>
{
	private readonly IAdminQueries _queries;

	public GetAdminBlockedIpsQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<IReadOnlyList<AdminBlockedIpDto>> Handle(GetAdminBlockedIpsQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetBlockedIpsAsync(cancellationToken);
	}
}
