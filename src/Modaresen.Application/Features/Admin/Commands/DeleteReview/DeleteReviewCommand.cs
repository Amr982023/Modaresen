using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.DeleteReview;

public record DeleteReviewCommand(Guid ReviewId, string AdminEmail) : IRequest<Unit>, IBaseRequest;
