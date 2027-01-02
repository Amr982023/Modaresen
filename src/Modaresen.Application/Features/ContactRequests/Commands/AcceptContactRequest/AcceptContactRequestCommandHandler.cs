using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Application.Features.StudentAccounts.Commands;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;

public class AcceptContactRequestCommandHandler : IRequestHandler<AcceptContactRequestCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailSender _email;

	public AcceptContactRequestCommandHandler(IUnitOfWork unitOfWork, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_email = email;
	}

	public async Task<bool> Handle(AcceptContactRequestCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.TeacherAccountId, cancellationToken)) ?? throw new AuthenticationFailedException("teacher account not found");
		Teacher? teacher = await _unitOfWork.Teachers.GetByIdAsync(account.TeacherId, cancellationToken);
		Guid studentId;
		await _unitOfWork.BeginTransactionAsync(cancellationToken);
		try
		{
			ContactRequest contactRequest = (await _unitOfWork.ContactRequests.GetForUpdateAsync(request.ContactRequestId, cancellationToken)) ?? throw new DomainException("request not found");
			if (contactRequest.TeacherId != account.TeacherId)
			{
				throw new ForbiddenException("this request was not sent to you");
			}
			contactRequest.Accept();
			studentId = contactRequest.StudentUserId;
			await _unitOfWork.SaveChangesAsync(cancellationToken);
			await _unitOfWork.CommitAsync(cancellationToken);
		}
		catch
		{
			await _unitOfWork.RollbackAsync(cancellationToken);
			throw;
		}
		await NotifyStudentAsync(studentId, teacher?.Name ?? "المدرس", cancellationToken);
		return true;
	}

	private async Task NotifyStudentAsync(Guid studentId, string teacherName, CancellationToken cancellationToken)
	{
		if (!_email.IsConfigured)
		{
			return;
		}
		try
		{
			StudentAccount? student = await _unitOfWork.StudentAccounts.GetByIdAsync(studentId, cancellationToken);
			if (student == null)
			{
				return;
			}
			await _email.SendAsync(
				student.Email,
				"المدرس وافق على طلبك",
				EmailTemplates.Notice(student.DisplayName, "المدرس وافق على طلبك", $"{teacherName} وافق على طلب الحصة. افتح حسابك وشوف تفاصيل الطلب ورقم المدرس.", "افتح حسابك", "https://modaresen-app.vercel.app/account"),
				cancellationToken);
		}
		catch
		{
			// A mail problem must never fail the action itself.
		}
	}
}
