using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Application.Features.StudentAccounts.Queries.GetStudentRequestDetail;

public class GetStudentRequestDetailQueryHandler : IRequestHandler<GetStudentRequestDetailQuery, StudentRequestDetailDto?>
{
	private readonly IUnitOfWork _unitOfWork;

	public GetStudentRequestDetailQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<StudentRequestDetailDto?> Handle(GetStudentRequestDetailQuery request, CancellationToken cancellationToken)
	{
		StudentRequestDetailRow? row = await _unitOfWork.StudentAccounts.GetRequestDetailAsync(request.StudentAccountId, request.RequestId, cancellationToken);
		if (row == null)
		{
			return null;
		}
		return new StudentRequestDetailDto(
			row.Id, row.TeacherName, row.TeacherSlug, row.TeacherHeadline,
			row.SubjectName, row.GradeName, row.AreaName, row.ModeName,
			row.Status, row.CreatedAt, row.AcceptedAt, row.ConfirmedAt,
			row.StudentConfirmed, row.TeacherConfirmed, row.CanReview, row.HasReview,
			row.TeacherPhone, row.ReviewScore, row.ReviewText, row.ReviewCreatedAt);
	}
}
