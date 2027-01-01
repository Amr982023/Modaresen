using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminTeachers;

public class GetAdminTeachersQueryHandler : IRequestHandler<GetAdminTeachersQuery, PagedResult<AdminTeacherRowDto>>
{
	private readonly IAdminQueries _queries;

	public GetAdminTeachersQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<PagedResult<AdminTeacherRowDto>> Handle(GetAdminTeachersQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetTeachersAsync(request.Filter, cancellationToken);
	}
}
