using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Reviews;

/// <summary>
/// Removing a review the marketplace should not carry. The teacher's average is recomputed
/// from the reviews that are left, so the profile never keeps a rating it did not earn.
/// </summary>
public record DeleteReviewCommand(Guid ReviewId, string AdminEmail) : IRequest<Unit>;

public class DeleteReviewCommandHandler : IRequestHandler<DeleteReviewCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteReviewCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(request.ReviewId, cancellationToken)
            ?? throw new DomainException("review not found");

        var teacher = await _unitOfWork.Teachers.GetByIdAsync(review.TeacherId, cancellationToken);
        var remaining = (await _unitOfWork.Reviews.GetForTeacherAsync(review.TeacherId, cancellationToken))
            .Where(r => r.Id != review.Id)
            .ToList();

        _unitOfWork.Reviews.Remove(review);

        if (teacher is not null)
        {
            var average = remaining.Count == 0 ? 0 : remaining.Average(r => r.Score);
            teacher.RecalculateRating(average, remaining.Count);
        }

        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, "review.delete", "Review", review.Id.ToString(),
                $"teacher={review.TeacherId}; score={review.Score}"),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
