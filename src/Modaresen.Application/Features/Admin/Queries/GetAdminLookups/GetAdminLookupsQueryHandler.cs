using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminLookups;

public class GetAdminLookupsQueryHandler : IRequestHandler<GetAdminLookupsQuery, AdminLookupsDto>
{
	private readonly IAdminQueries _queries;

	public GetAdminLookupsQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<AdminLookupsDto> Handle(GetAdminLookupsQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetLookupsAsync(cancellationToken);
	}
}
