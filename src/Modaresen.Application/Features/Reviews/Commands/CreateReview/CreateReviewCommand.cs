using System;
using MediatR;

namespace Modaresen.Application.Features.Reviews.Commands.CreateReview;

public record CreateReviewCommand(Guid ContactRequestId, Guid StudentAccountId, int Score, string Text) : IRequest<Guid>, IBaseRequest;
