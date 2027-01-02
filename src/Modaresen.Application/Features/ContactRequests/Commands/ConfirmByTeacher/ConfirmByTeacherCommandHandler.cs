using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmByTeacher;

public class ConfirmByTeacherCommandHandler : IRequestHandler<ConfirmByTeacherCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	public ConfirmByTeacherCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<bool> Handle(ConfirmByTeacherCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.TeacherAccountId, cancellationToken)) ?? throw new AuthenticationFailedException("teacher account not found");
		await _unitOfWork.BeginTransactionAsync(cancellationToken);
		try
		{
			ContactRequest contactRequest = (await _unitOfWork.ContactRequests.GetForUpdateAsync(request.ContactRequestId, cancellationToken)) ?? throw new DomainException("request not found");
			if (contactRequest.TeacherId != account.TeacherId)
			{
				throw new ForbiddenException("this request was not sent to you");
			}
			contactRequest.ConfirmByTeacher();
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
