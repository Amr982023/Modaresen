using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Common.Exceptions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.TeacherAccounts.Queries.GetMyDocuments;

public class GetMyDocumentsQueryHandler : IRequestHandler<GetMyDocumentsQuery, IReadOnlyList<MyDocumentDto>>
{
	private readonly IUnitOfWork _unitOfWork;

	public GetMyDocumentsQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<IReadOnlyList<MyDocumentDto>> Handle(GetMyDocumentsQuery request, CancellationToken cancellationToken)
	{
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.TeacherAccountId, cancellationToken)) ?? throw new AuthenticationFailedException("account not found");
		IReadOnlyList<TeacherDocument> documents = await _unitOfWork.TeacherDocuments.GetForTeacherAsync(account.TeacherId, cancellationToken);
		return documents.Select(d => new MyDocumentDto(d.Id, (int)d.Kind, KindName(d.Kind), d.OriginalName, d.SizeBytes, d.Status.ToString(), d.ReviewNote, d.UploadedAt, d.ReviewedAt)).ToList();
	}

	public static string KindName(VerificationKind kind) => kind switch
	{
		VerificationKind.Identity => "بطاقة الرقم القومي",
		VerificationKind.Degree => "الشهادة الدراسية",
		VerificationKind.Phone => "إثبات رقم الموبايل",
		VerificationKind.TeachingPlace => "مكان التدريس",
		_ => kind.ToString()
	};
}
