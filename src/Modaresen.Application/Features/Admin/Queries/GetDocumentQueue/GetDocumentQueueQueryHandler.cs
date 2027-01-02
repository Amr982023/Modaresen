using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.TeacherAccounts.Queries.GetMyDocuments;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Queries.GetDocumentQueue;

public class GetDocumentQueueQueryHandler : IRequestHandler<GetDocumentQueueQuery, IReadOnlyList<DocumentQueueRowDto>>
{
	private readonly IUnitOfWork _unitOfWork;

	public GetDocumentQueueQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<IReadOnlyList<DocumentQueueRowDto>> Handle(GetDocumentQueueQuery request, CancellationToken cancellationToken)
	{
		IReadOnlyList<TeacherDocument> pending = await _unitOfWork.TeacherDocuments.GetPendingAsync(cancellationToken);
		List<DocumentQueueRowDto> rows = new List<DocumentQueueRowDto>();
		foreach (TeacherDocument document in pending)
		{
			Teacher teacher = await _unitOfWork.Teachers.GetByIdAsync(document.TeacherId, cancellationToken);
			rows.Add(new DocumentQueueRowDto(
				document.Id,
				document.TeacherId,
				teacher?.Name ?? "—",
				teacher?.Slug ?? string.Empty,
				(int)document.Kind,
				GetMyDocumentsQueryHandler.KindName(document.Kind),
				document.OriginalName,
				document.ContentType,
				document.SizeBytes,
				document.UploadedAt));
		}
		return rows;
	}
}
