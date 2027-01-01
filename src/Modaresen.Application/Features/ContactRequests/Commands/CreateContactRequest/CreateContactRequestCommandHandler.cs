using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;

public class CreateContactRequestCommandHandler : IRequestHandler<CreateContactRequestCommand, Guid>
{
	private readonly IUnitOfWork _unitOfWork;

	public CreateContactRequestCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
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
		return contactRequest.Id;
	}
}
