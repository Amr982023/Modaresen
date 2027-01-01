using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.ContactRequests.Commands.CreateContactRequest;

public class CreateContactRequestCommandHandler : IRequestHandler<CreateContactRequestCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateContactRequestCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Guid> Handle(CreateContactRequestCommand request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Teachers.GetBySlugAsync(request.TeacherSlug, cancellationToken)
            ?? throw new DomainException("teacher not found");

        // One open request per teacher per student.
        var existing = await _unitOfWork.ContactRequests
            .GetOpenForStudentAsync(teacher.Id, request.StudentUserId, cancellationToken);
        if (existing is not null)
            throw new DomainException("there is already an open request with this teacher");

        var contactRequest = ContactRequest.Send(
            teacher.Id,
            request.StudentUserId,
            request.StudentName,
            request.SubjectId,
            request.GradeId,
            request.AreaId,
            request.Mode);

        await _unitOfWork.ContactRequests.AddAsync(contactRequest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return contactRequest.Id;
    }
}
