using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Application.Features.StudentAccounts.Queries.GetStudentHistory;

public class GetStudentHistoryQueryHandler : IRequestHandler<GetStudentHistoryQuery, StudentHistoryDto?>
{
	private readonly IUnitOfWork _unitOfWork;

	public GetStudentHistoryQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<StudentHistoryDto?> Handle(GetStudentHistoryQuery request, CancellationToken cancellationToken)
	{
		StudentHistoryRow studentHistoryRow = await _unitOfWork.StudentAccounts.GetHistoryAsync(request.StudentAccountId, cancellationToken);
		if ((object)studentHistoryRow == null)
		{
			return null;
		}
		return new StudentHistoryDto(studentHistoryRow.StudentId, studentHistoryRow.DisplayName, studentHistoryRow.Email, studentHistoryRow.Requests.Select((StudentRequestRow r) => new StudentRequestRowDto(r.Id, r.TeacherName, r.TeacherSlug, r.Status, r.CreatedAt, r.AcceptedAt, r.CanReview, r.HasReview, r.StudentConfirmed, r.TeacherConfirmed)).ToList(), studentHistoryRow.Reviews.Select((StudentReviewRow r) => new StudentReviewRowDto(r.Id, r.TeacherName, r.TeacherSlug, r.Score, r.Text, r.CreatedAt)).ToList());
	}
}
