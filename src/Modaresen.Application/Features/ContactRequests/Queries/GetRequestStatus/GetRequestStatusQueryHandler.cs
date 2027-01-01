using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Application.Features.ContactRequests.Queries.GetRequestStatus;

public class GetRequestStatusQueryHandler : IRequestHandler<GetRequestStatusQuery, ContactRequestStatusRow?>
{
	private readonly IUnitOfWork _unitOfWork;

	public GetRequestStatusQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public Task<ContactRequestStatusRow?> Handle(GetRequestStatusQuery request, CancellationToken cancellationToken)
	{
		return _unitOfWork.ContactRequests.GetStatusAsync(request.RequestId, cancellationToken);
	}
}
