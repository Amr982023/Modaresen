using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence;

public class ModaresenDbContext : DbContext
{
	public DbSet<Teacher> Teachers => ((DbContext)this).Set<Teacher>();

	public DbSet<TeacherPrice> TeacherPrices => ((DbContext)this).Set<TeacherPrice>();

	public DbSet<Subject> Subjects => ((DbContext)this).Set<Subject>();

	public DbSet<Grade> Grades => ((DbContext)this).Set<Grade>();

	public DbSet<Area> Areas => ((DbContext)this).Set<Area>();

	public DbSet<ContactRequest> ContactRequests => ((DbContext)this).Set<ContactRequest>();

	public DbSet<Review> Reviews => ((DbContext)this).Set<Review>();

	public DbSet<AdminUser> AdminUsers => ((DbContext)this).Set<AdminUser>();

	public DbSet<TeacherAccount> TeacherAccounts => ((DbContext)this).Set<TeacherAccount>();

	public DbSet<StudentAccount> StudentAccounts => ((DbContext)this).Set<StudentAccount>();

	public DbSet<TeacherVideo> TeacherVideos => ((DbContext)this).Set<TeacherVideo>();

	public DbSet<IdempotencyRecord> IdempotencyRecords => ((DbContext)this).Set<IdempotencyRecord>();

	public DbSet<FeeCharge> FeeCharges => ((DbContext)this).Set<FeeCharge>();

	public DbSet<BlockedIp> BlockedIps => ((DbContext)this).Set<BlockedIp>();

	public DbSet<AdminAuditEntry> AdminAudit => ((DbContext)this).Set<AdminAuditEntry>();

	public DbSet<TeacherDocument> TeacherDocuments => Set<TeacherDocument>();

	public DbSet<FeaturedPlan> FeaturedPlans => ((DbContext)this).Set<FeaturedPlan>();

	public DbSet<TeacherSubscription> TeacherSubscriptions => ((DbContext)this).Set<TeacherSubscription>();

	public ModaresenDbContext(DbContextOptions<ModaresenDbContext> options)
		: base((DbContextOptions)(object)options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(ModaresenDbContext).Assembly, (Func<Type, bool>)null);
		foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
		{
			if (typeof(IConcurrencyGuarded).IsAssignableFrom(((IReadOnlyTypeBase)entityType).ClrType))
			{
				modelBuilder.Entity(((IReadOnlyTypeBase)entityType).ClrType).Property("RowVersion").IsConcurrencyToken(true);
			}
		}
		base.OnModelCreating(modelBuilder);
	}

	private void StampConcurrencyTokens()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		foreach (EntityEntry<IConcurrencyGuarded> item in ((DbContext)this).ChangeTracker.Entries<IConcurrencyGuarded>())
		{
			EntityState state = ((EntityEntry)item).State;
			if (state == EntityState.Added || state == EntityState.Modified)
			{
				item.Entity.RowVersion = Guid.NewGuid();
			}
		}
	}

	public override int SaveChanges()
	{
		StampConcurrencyTokens();
		return base.SaveChanges();
	}

	public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		StampConcurrencyTokens();
		return base.SaveChangesAsync(cancellationToken);
	}
}
