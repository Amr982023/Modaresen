using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence;

/// <summary>DbSets only. Entity configuration lives in Persistence/Configurations.</summary>
public class ModaresenDbContext : DbContext
{
    public ModaresenDbContext(DbContextOptions<ModaresenDbContext> options) : base(options) { }

    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<TeacherPrice> TeacherPrices => Set<TeacherPrice>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<ContactRequest> ContactRequests => Set<ContactRequest>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<FeeCharge> FeeCharges => Set<FeeCharge>();
    public DbSet<BlockedIp> BlockedIps => Set<BlockedIp>();
    public DbSet<AdminAuditEntry> AdminAudit => Set<AdminAuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ModaresenDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
