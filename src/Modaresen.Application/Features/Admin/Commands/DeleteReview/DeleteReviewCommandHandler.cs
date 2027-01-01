using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.DeleteReview;

public class DeleteReviewCommandHandler : IRequestHandler<DeleteReviewCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public DeleteReviewCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
	{
		Review review = (await _unitOfWork.Reviews.GetByIdAsync(request.ReviewId, cancellationToken)) ?? throw new DomainException("review not found");
		Teacher teacher = await _unitOfWork.Teachers.GetByIdAsync(review.TeacherId, cancellationToken);
		List<Review> list = (await _unitOfWork.Reviews.GetForTeacherAsync(review.TeacherId, cancellationToken)).Where((Review r) => r.Id != review.Id).ToList();
		_unitOfWork.Reviews.Remove(review);
		if (teacher != null)
		{
			double average = ((list.Count == 0) ? 0.0 : list.Average((Review r) => r.Score));
			teacher.RecalculateRating(average, list.Count);
		}
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "review.delete", "Review", review.Id.ToString(), $"teacher={review.TeacherId}; score={review.Score}"), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
