using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;

public class ConfirmInteractionCommandHandler : IRequestHandler<ConfirmInteractionCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	public ConfirmInteractionCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<bool> Handle(ConfirmInteractionCommand request, CancellationToken cancellationToken)
	{
		await _unitOfWork.BeginTransactionAsync(cancellationToken);
		try
		{
			ContactRequest obj = (await _unitOfWork.ContactRequests.GetForUpdateAsync(request.ContactRequestId, cancellationToken)) ?? throw new DomainException("request not found");
			if (obj.StudentUserId != request.StudentAccountId)
			{
				throw new DomainException("only the student can confirm the interaction");
			}
			obj.ConfirmByStudent();
			await _unitOfWork.SaveChangesAsync(cancellationToken);
			await _unitOfWork.CommitAsync(cancellationToken);
			return true;
		}
		catch
		{
			await _unitOfWork.RollbackAsync(cancellationToken);
			throw;
		}
	}
}
