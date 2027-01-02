using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.ReviewDocument;

/// <summary>
/// Approving a document also marks that kind of verification on the teacher, so the queue is the
/// one place verification comes from.
/// </summary>
public class ReviewDocumentCommandHandler : IRequestHandler<ReviewDocumentCommand, bool>
{
	private readonly IUnitOfWork _unitOfWork;

	public ReviewDocumentCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<bool> Handle(ReviewDocumentCommand request, CancellationToken cancellationToken)
	{
		TeacherDocument document = (await _unitOfWork.TeacherDocuments.GetByIdAsync(request.DocumentId, cancellationToken)) ?? throw new DomainException("المستند مش موجود");
		document.Review(request.Approved, request.Note);
		Teacher teacher = await _unitOfWork.Teachers.GetByIdAsync(document.TeacherId, cancellationToken);
		if (teacher != null)
		{
			teacher.SetVerification(document.Kind, request.Approved, request.Approved ? "اعتماد من مراجعة المستندات" : (string.IsNullOrWhiteSpace(request.Note) ? "المستند مرفوض" : request.Note));
		}
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.ReviewedBy, request.Approved ? "اعتماد مستند" : "رفض مستند", "TeacherDocument", document.Id.ToString(), teacher?.Name ?? string.Empty), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return true;
	}
}
