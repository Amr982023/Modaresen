using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminAudit;

public class GetAdminAuditQueryHandler : IRequestHandler<GetAdminAuditQuery, IReadOnlyList<AdminAuditRowDto>>
{
	private readonly IAdminQueries _queries;

	public GetAdminAuditQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<IReadOnlyList<AdminAuditRowDto>> Handle(GetAdminAuditQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetAuditAsync(request.Take, cancellationToken);
	}
}
