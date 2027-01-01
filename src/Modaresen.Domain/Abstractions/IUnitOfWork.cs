namespace Modaresen.Domain.Abstractions;

/// <summary>
/// Handlers reach repositories only through the unit of work, and a command handler saves
/// exactly once, at the end.
/// </summary>
public interface IUnitOfWork
{
    ITeacherRepository Teachers { get; }
    IContactRequestRepository ContactRequests { get; }
    IReviewRepository Reviews { get; }
    IAdminUserRepository Admins { get; }
    IFeeRepository Fees { get; }
    IBlockedIpRepository BlockedIps { get; }
    IAdminAuditRepository Audit { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
