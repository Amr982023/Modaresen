using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Queries.GetMyTeacherRequests;

public class GetMyTeacherRequestsQueryHandler : IRequestHandler<GetMyTeacherRequestsQuery, IReadOnlyList<MyTeacherRequestRowDto>>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly ITeacherQueries _queries;

	public GetMyTeacherRequestsQueryHandler(IUnitOfWork unitOfWork, ITeacherQueries queries)
	{
		_unitOfWork = unitOfWork;
		_queries = queries;
	}

	public async Task<IReadOnlyList<MyTeacherRequestRowDto>> Handle(GetMyTeacherRequestsQuery request, CancellationToken cancellationToken)
	{
		TeacherAccount account = await _unitOfWork.TeacherAccounts.GetByIdAsync(request.AccountId, cancellationToken)
			?? throw new AuthenticationFailedException("account not found");
		return await _queries.GetMyRequestsAsync(account.TeacherId, cancellationToken);
	}
}
