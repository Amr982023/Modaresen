using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminTeacher;

public class GetAdminTeacherQueryHandler : IRequestHandler<GetAdminTeacherQuery, AdminTeacherDetailDto?>
{
	private readonly IAdminQueries _queries;

	public GetAdminTeacherQueryHandler(IAdminQueries queries)
	{
		_queries = queries;
	}

	public Task<AdminTeacherDetailDto?> Handle(GetAdminTeacherQuery request, CancellationToken cancellationToken)
	{
		return _queries.GetTeacherAsync(request.Id, cancellationToken);
	}
}
