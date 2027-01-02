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

namespace Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;

public class CreateContactRequestCommandHandler : IRequestHandler<CreateContactRequestCommand, Guid>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IEmailSender _email;

	public CreateContactRequestCommandHandler(IUnitOfWork unitOfWork, IEmailSender email)
	{
		_unitOfWork = unitOfWork;
		_email = email;
	}

	public async Task<Guid> Handle(CreateContactRequestCommand request, CancellationToken cancellationToken)
	{
		StudentAccount student = (await _unitOfWork.StudentAccounts.GetByIdAsync(request.StudentAccountId, cancellationToken)) ?? throw new AuthenticationFailedException("student account not found");
		if (!student.EmailVerified)
		{
			throw new ForbiddenException("أكد بريدك الأول علشان تبعت طلب");
		}
		Teacher teacher = (await _unitOfWork.Teachers.GetBySlugAsync(request.TeacherSlug, cancellationToken)) ?? throw new DomainException("teacher not found");
		if (await _unitOfWork.ContactRequests.GetOpenForStudentAsync(teacher.Id, student.Id, cancellationToken) != null)
		{
			throw new DomainException("there is already an open request with this teacher");
		}
		ContactRequest contactRequest = ContactRequest.Send(teacher.Id, student.Id, student.DisplayName, request.SubjectId, request.GradeId, request.AreaId, request.Mode);
		await _unitOfWork.ContactRequests.AddAsync(contactRequest, cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		await NotifyTeacherAsync(teacher, student, cancellationToken);
		return contactRequest.Id;
	}

	private async Task NotifyTeacherAsync(Teacher teacher, StudentAccount student, CancellationToken cancellationToken)
	{
		if (!_email.IsConfigured)
		{
			return;
		}
		try
		{
			TeacherAccount? account = await _unitOfWork.TeacherAccounts.GetByTeacherIdAsync(teacher.Id, cancellationToken);
			if (account == null)
			{
				return;
			}
			await _email.SendAsync(
				account.Email,
				"وصلك طلب حصة جديد على مدرسين بورسعيد",
				EmailTemplates.Notice(teacher.Name, "وصلك طلب جديد", $"{student.DisplayName} بعتلك طلب حصة. افتح منطقة المدرس وشوف الطلب، ووافق عليه لو مناسب لك.", "افتح منطقة المدرس", "https://modaresen-app.vercel.app/teacher"),
				cancellationToken);
		}
		catch
		{
			// A mail problem must never fail the request itself.
		}
	}
}
