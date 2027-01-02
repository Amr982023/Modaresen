using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Modaresen.Domain.Abstractions;
using Modaresen.Infrastructure.Persistence.Repositories;

namespace Modaresen.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
	private readonly ModaresenDbContext _context;

	private IDbContextTransaction? _transaction;

	public ITeacherRepository Teachers { get; }

	public IContactRequestRepository ContactRequests { get; }

	public IReviewRepository Reviews { get; }

	public IAdminUserRepository Admins { get; }

	public ITeacherAccountRepository TeacherAccounts { get; }

	public IStudentAccountRepository StudentAccounts { get; }

	public ITeacherVideoRepository TeacherVideos { get; }

	public IFeeRepository Fees { get; }

	public IBlockedIpRepository BlockedIps { get; }

	public IAdminAuditRepository Audit { get; }

	public IFeaturedRepository Featured { get; }

	public ITeacherDocumentRepository TeacherDocuments { get; }

	public UnitOfWork(ModaresenDbContext context)
	{
		_context = context;
		Teachers = new TeacherRepository(context);
		ContactRequests = new ContactRequestRepository(context);
		Reviews = new ReviewRepository(context);
		Admins = new AdminUserRepository(context);
		TeacherAccounts = new TeacherAccountRepository(context);
		StudentAccounts = new StudentAccountRepository(context);
		TeacherVideos = new TeacherVideoRepository(context);
		Fees = new FeeRepository(context);
		BlockedIps = new BlockedIpRepository(context);
		Audit = new AdminAuditRepository(context);
		Featured = new FeaturedRepository(context);
		TeacherDocuments = new TeacherDocumentRepository(context);
	}

	public async Task BeginTransactionAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		_transaction = await ((DbContext)_context).Database.BeginTransactionAsync(cancellationToken);
	}

	public async Task CommitAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (_transaction != null)
		{
			await _transaction.CommitAsync(cancellationToken);
			await ((IAsyncDisposable)_transaction).DisposeAsync();
			_transaction = null;
		}
	}

	public async Task RollbackAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (_transaction != null)
		{
			await _transaction.RollbackAsync(cancellationToken);
			await ((IAsyncDisposable)_transaction).DisposeAsync();
			_transaction = null;
		}
	}

	public void MarkAddedIfNew(object entity)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		EntityEntry val = ((DbContext)_context).Entry(entity);
		if ((int)val.State != 1)
		{
			val.State = (EntityState)4;
		}
	}

	public void MarkAdded(object entity)
	{
		((DbContext)_context).Entry(entity).State = (EntityState)4;
	}

	public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return ((DbContext)_context).SaveChangesAsync(cancellationToken);
	}
}
