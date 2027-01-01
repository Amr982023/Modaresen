using MediatR;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;

public record ConfirmInteractionCommand(Guid ContactRequestId, Guid StudentUserId) : IRequest<bool>;
