using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.BlockIp;

public class BlockIpCommandHandler : IRequestHandler<BlockIpCommand, Guid>
{
	private readonly IUnitOfWork _unitOfWork;

	public BlockIpCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Guid> Handle(BlockIpCommand request, CancellationToken cancellationToken)
	{
		string address = request.IpAddress.Trim();
		BlockedIp blockedIp = await _unitOfWork.BlockedIps.GetByAddressAsync(address, cancellationToken);
		if (blockedIp != null)
		{
			return blockedIp.Id;
		}
		BlockedIp entry = BlockedIp.Create(address, request.Reason, request.AdminEmail);
		await _unitOfWork.BlockedIps.AddAsync(entry, cancellationToken);
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "ip.block", "BlockedIp", entry.Id.ToString(), address), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return entry.Id;
	}
}
