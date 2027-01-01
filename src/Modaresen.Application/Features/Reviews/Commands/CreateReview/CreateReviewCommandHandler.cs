using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Reviews.Commands.CreateReview;

public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateReviewCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Guid> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var contactRequest = await _unitOfWork.ContactRequests.GetByIdAsync(request.ContactRequestId, cancellationToken)
            ?? throw new DomainException("request not found");

        if (contactRequest.StudentUserId != request.StudentUserId)
            throw new DomainException("only the student of this request can review it");

        if (await _unitOfWork.Reviews.ExistsForRequestAsync(contactRequest.Id, cancellationToken))
            throw new DomainException("this interaction already has a review");

        // The domain refuses anything that is not confirmed by both sides.
        var review = Review.CreateFromConfirmedInteraction(contactRequest, request.Score, request.Text);

        var teacher = await _unitOfWork.Teachers.GetByIdAsync(contactRequest.TeacherId, cancellationToken)
            ?? throw new DomainException("teacher not found");

        await _unitOfWork.Reviews.AddAsync(review, cancellationToken);
        teacher.ApplyReview(request.Score);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return review.Id;
    }
}
