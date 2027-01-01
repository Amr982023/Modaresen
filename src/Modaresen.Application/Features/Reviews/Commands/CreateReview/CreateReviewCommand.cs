using MediatR;

namespace Modaresen.Application.Features.Reviews.Commands.CreateReview;

public record CreateReviewCommand(Guid ContactRequestId, Guid StudentUserId, int Score, string Text) : IRequest<Guid>;
