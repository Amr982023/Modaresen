using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;

namespace Modaresen.Application.Features.ContactRequests.Commands.AcceptContactRequest;

public class AcceptContactRequestCommandHandler : IRequestHandler<AcceptContactRequestCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public AcceptContactRequestCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(AcceptContactRequestCommand request, CancellationToken cancellationToken)
    {
        var contactRequest = await _unitOfWork.ContactRequests.GetByIdAsync(request.ContactRequestId, cancellationToken)
            ?? throw new DomainException("request not found");

        contactRequest.Accept();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
