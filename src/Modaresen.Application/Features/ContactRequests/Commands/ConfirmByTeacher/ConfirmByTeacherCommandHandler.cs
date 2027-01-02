using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Application.Features.StudentAccounts.Commands;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmByTeacher;

public class ConfirmByTeacherCommandHandler : IRequestHandler<ConfirmByTeacherCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailSender _email;

	public ConfirmByTeacherCommandHandler(IUnitOfWork unitOfWork, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_email = email;
	}

	public async Task<bool> Handle(ConfirmByTeacherCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.TeacherAccountId, cancellationToken)) ?? throw new AuthenticationFailedException("teacher account not found");
		Guid studentId;
		bool fullyConfirmed;
		await _unitOfWork.BeginTransactionAsync(cancellationToken);
		try
		{
			ContactRequest contactRequest = (await _unitOfWork.ContactRequests.GetForUpdateAsync(request.ContactRequestId, cancellationToken)) ?? throw new DomainException("request not found");
			if (contactRequest.TeacherId != account.TeacherId)
			{
				throw new ForbiddenException("this request was not sent to you");
			}
			contactRequest.ConfirmByTeacher();
			studentId = contactRequest.StudentUserId;
			fullyConfirmed = contactRequest.Status == Domain.Enums.ContactRequestStatus.Confirmed;
			await _unitOfWork.SaveChangesAsync(cancellationToken);
			await _unitOfWork.CommitAsync(cancellationToken);
		}
		catch
		{
			await _unitOfWork.RollbackAsync(cancellationToken);
			throw;
		}
		await NotifyStudentAsync(studentId, fullyConfirmed, cancellationToken);
		return true;
	}

	private async Task NotifyStudentAsync(Guid studentId, bool fullyConfirmed, CancellationToken cancellationToken)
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
			string body = fullyConfirmed
				? "المدرس أكد إن الحصة حصلت، وانت كنت أكدتها. الحصة بقت مؤكدة من الطرفين، وتقدر تكتب تقييمك دلوقتي."
				: "المدرس أكد إن الحصة حصلت. باقي إنك تأكدها من حسابك، وبعدها التقييم بيفتح.";
			await _email.SendAsync(
				student.Email,
				"المدرس أكد الحصة",
				EmailTemplates.Notice(student.DisplayName, "المدرس أكد الحصة", body, "افتح حسابك", "https://modaresen-app.vercel.app/account"),
				cancellationToken);
		}
		catch
		{
			// A mail problem must never fail the action itself.
		}
	}
}
