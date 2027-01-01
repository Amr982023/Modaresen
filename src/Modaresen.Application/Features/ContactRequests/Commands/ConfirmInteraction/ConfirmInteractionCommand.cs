using System;
using MediatR;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;

public record ConfirmInteractionCommand(Guid ContactRequestId, Guid StudentAccountId) : IRequest<bool>, IBaseRequest;
