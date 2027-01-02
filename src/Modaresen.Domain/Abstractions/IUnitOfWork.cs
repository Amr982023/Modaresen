using System.Threading;
using System.Threading.Tasks;

namespace Modaresen.Domain.Abstractions;

public interface IUnitOfWork
{
	ITeacherRepository Teachers { get; }

	IContactRequestRepository ContactRequests { get; }

	IReviewRepository Reviews { get; }

	IAdminUserRepository Admins { get; }

	ITeacherAccountRepository TeacherAccounts { get; }

	IStudentAccountRepository StudentAccounts { get; }

	ITeacherVideoRepository TeacherVideos { get; }

	IFeeRepository Fees { get; }

	IBlockedIpRepository BlockedIps { get; }

	IAdminAuditRepository Audit { get; }

	IFeaturedRepository Featured { get; }

	ITeacherDocumentRepository TeacherDocuments { get; }

	void MarkAdded(object entity);

	void MarkAddedIfNew(object entity);

	Task BeginTransactionAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task CommitAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task RollbackAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken));
}
