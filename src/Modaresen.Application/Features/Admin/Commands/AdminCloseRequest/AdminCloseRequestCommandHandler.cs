using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.AdminCloseRequest;

public class AdminCloseRequestCommandHandler : IRequestHandler<AdminCloseRequestCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public AdminCloseRequestCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(AdminCloseRequestCommand request, CancellationToken cancellationToken)
	{
		ContactRequest contactRequest = (await _unitOfWork.ContactRequests.GetByIdAsync(request.Id, cancellationToken)) ?? throw new DomainException("request not found");
		contactRequest.Cancel();
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "request.cancel", "ContactRequest", contactRequest.Id.ToString(), contactRequest.StudentName), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
