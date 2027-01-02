using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Features.StudentAccounts.Commands;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;

public class ConfirmInteractionCommandHandler : IRequestHandler<ConfirmInteractionCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailSender _email;

	public ConfirmInteractionCommandHandler(IUnitOfWork unitOfWork, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_email = email;
	}

	public async Task<bool> Handle(ConfirmInteractionCommand request, CancellationToken cancellationToken)
	{
		Guid teacherId;
		bool fullyConfirmed;
		await _unitOfWork.BeginTransactionAsync(cancellationToken);
		try
		{
			ContactRequest contactRequest = (await _unitOfWork.ContactRequests.GetForUpdateAsync(request.ContactRequestId, cancellationToken)) ?? throw new DomainException("request not found");
			if (contactRequest.StudentUserId != request.StudentAccountId)
			{
				throw new DomainException("only the student can confirm the interaction");
			}
			contactRequest.ConfirmByStudent();
			teacherId = contactRequest.TeacherId;
			fullyConfirmed = contactRequest.Status == Domain.Enums.ContactRequestStatus.Confirmed;
			await _unitOfWork.SaveChangesAsync(cancellationToken);
			await _unitOfWork.CommitAsync(cancellationToken);
		}
		catch
		{
			await _unitOfWork.RollbackAsync(cancellationToken);
			throw;
		}
		await NotifyTeacherAsync(teacherId, fullyConfirmed, cancellationToken);
		return true;
	}

	private async Task NotifyTeacherAsync(Guid teacherId, bool fullyConfirmed, CancellationToken cancellationToken)
	{
		if (!_email.IsConfigured)
		{
			return;
		}
		try
		{
			TeacherAccount? account = await _unitOfWork.TeacherAccounts.GetByTeacherIdAsync(teacherId, cancellationToken);
			if (account == null)
			{
				return;
			}
			Teacher? teacher = await _unitOfWork.Teachers.GetByIdAsync(teacherId, cancellationToken);
			string body = fullyConfirmed
				? "الطالب أكد إن الحصة حصلت، وانت كنت أكدتها. الحصة بقت مؤكدة من الطرفين، والتقييم اتفتح للطالب."
				: "الطالب أكد إن الحصة حصلت. باقي إنك تأكدها من منطقة المدرس، وبعدها التقييم بيفتح.";
			await _email.SendAsync(
				account.Email,
				"الطالب أكد الحصة",
				EmailTemplates.Notice(teacher?.Name ?? "مدرس", "الطالب أكد الحصة", body, "افتح منطقة المدرس", "https://modaresen-app.vercel.app/teacher"),
				cancellationToken);
		}
		catch
		{
			// A mail problem must never fail the action itself.
		}
	}
}
