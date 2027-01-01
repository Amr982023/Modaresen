using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.UnblockIp;

public class UnblockIpCommandHandler : IRequestHandler<UnblockIpCommand, Unit>
{
	private readonly IUnitOfWork _unitOfWork;

	public UnblockIpCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<Unit> Handle(UnblockIpCommand request, CancellationToken cancellationToken)
	{
		BlockedIp blockedIp = (await _unitOfWork.BlockedIps.GetByIdAsync(request.Id, cancellationToken)) ?? throw new DomainException("block not found");
		_unitOfWork.BlockedIps.Remove(blockedIp);
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "ip.unblock", "BlockedIp", blockedIp.Id.ToString(), blockedIp.IpAddress), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return Unit.Value;
	}
}
