using FluentValidation;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.IpBlocks;

public record BlockIpCommand(string IpAddress, string Reason, string AdminEmail) : IRequest<Guid>;

public class BlockIpCommandHandler : IRequestHandler<BlockIpCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public BlockIpCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Guid> Handle(BlockIpCommand request, CancellationToken cancellationToken)
    {
        var address = request.IpAddress.Trim();

        var existing = await _unitOfWork.BlockedIps.GetByAddressAsync(address, cancellationToken);
        if (existing is not null) return existing.Id;

        var entry = BlockedIp.Create(address, request.Reason, request.AdminEmail);
        await _unitOfWork.BlockedIps.AddAsync(entry, cancellationToken);
        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, "ip.block", "BlockedIp", entry.Id.ToString(), address),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return entry.Id;
    }
}

public class BlockIpCommandValidator : AbstractValidator<BlockIpCommand>
{
    public BlockIpCommandValidator()
    {
        RuleFor(x => x.IpAddress).NotEmpty().MaximumLength(64);
    }
}

public record UnblockIpCommand(Guid Id, string AdminEmail) : IRequest<Unit>;

public class UnblockIpCommandHandler : IRequestHandler<UnblockIpCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public UnblockIpCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(UnblockIpCommand request, CancellationToken cancellationToken)
    {
        var entry = await _unitOfWork.BlockedIps.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new DomainException("block not found");

        _unitOfWork.BlockedIps.Remove(entry);
        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, "ip.unblock", "BlockedIp", entry.Id.ToString(), entry.IpAddress),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
