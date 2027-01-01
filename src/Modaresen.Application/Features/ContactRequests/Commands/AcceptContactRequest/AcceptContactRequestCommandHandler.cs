using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;

public class AcceptContactRequestCommandHandler : IRequestHandler<AcceptContactRequestCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	public AcceptContactRequestCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<bool> Handle(AcceptContactRequestCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.TeacherAccountId, cancellationToken)) ?? throw new AuthenticationFailedException("teacher account not found");
		await _unitOfWork.BeginTransactionAsync(cancellationToken);
		try
		{
			ContactRequest obj = (await _unitOfWork.ContactRequests.GetForUpdateAsync(request.ContactRequestId, cancellationToken)) ?? throw new DomainException("request not found");
			if (obj.TeacherId != account.TeacherId)
			{
				throw new ForbiddenException("this request was not sent to you");
			}
			obj.Accept();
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
