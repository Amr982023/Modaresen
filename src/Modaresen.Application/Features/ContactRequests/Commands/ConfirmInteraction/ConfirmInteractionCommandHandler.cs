using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;

namespace Modaresen.Application.Features.ContactRequests.Commands.ConfirmInteraction;

public class ConfirmInteractionCommandHandler : IRequestHandler<ConfirmInteractionCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public ConfirmInteractionCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(ConfirmInteractionCommand request, CancellationToken cancellationToken)
    {
        var contactRequest = await _unitOfWork.ContactRequests.GetByIdAsync(request.ContactRequestId, cancellationToken)
            ?? throw new DomainException("request not found");

        if (contactRequest.StudentUserId != request.StudentUserId)
            throw new DomainException("only the student can confirm the interaction");

        contactRequest.ConfirmByStudent();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
