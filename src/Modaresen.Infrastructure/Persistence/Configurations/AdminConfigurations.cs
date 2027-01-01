using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
{
    public void Configure(EntityTypeBuilder<AdminUser> builder)
    {
        builder.ToTable("AdminUsers");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Email).HasMaxLength(200).IsRequired();
        builder.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
        builder.Property(u => u.DisplayName).HasMaxLength(120);
        builder.Property(u => u.CreatedAt).HasConversion(v => v.UtcDateTime, v => new DateTimeOffset(v, TimeSpan.Zero));
        builder.Property(u => u.LastLoginAt).HasConversion(
            v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
            v => v.HasValue ? new DateTimeOffset(v.Value, TimeSpan.Zero) : (DateTimeOffset?)null);
        builder.HasIndex(u => u.Email).IsUnique();
    }
}

public class FeeChargeConfiguration : IEntityTypeConfiguration<FeeCharge>
{
    public void Configure(EntityTypeBuilder<FeeCharge> builder)
    {
        builder.ToTable("FeeCharges");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.PeriodLabel).HasMaxLength(20).IsRequired();
        builder.Property(f => f.Amount).HasPrecision(18, 2);
        builder.Property(f => f.Status).HasConversion<int>();
        builder.Property(f => f.Note).HasMaxLength(500);
        builder.Property(f => f.CreatedAt).HasConversion(v => v.UtcDateTime, v => new DateTimeOffset(v, TimeSpan.Zero));
        builder.Property(f => f.DueAt).HasConversion(
            v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
            v => v.HasValue ? new DateTimeOffset(v.Value, TimeSpan.Zero) : (DateTimeOffset?)null);
        builder.Property(f => f.PaidAt).HasConversion(
            v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
            v => v.HasValue ? new DateTimeOffset(v.Value, TimeSpan.Zero) : (DateTimeOffset?)null);

        // One charge per teacher per period, and the "who owes for this period" lookup.
        builder.HasIndex(f => new { f.TeacherId, f.PeriodLabel }).IsUnique();
        builder.HasIndex(f => new { f.PeriodLabel, f.Status });

        builder.HasOne(f => f.Teacher).WithMany().HasForeignKey(f => f.TeacherId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class BlockedIpConfiguration : IEntityTypeConfiguration<BlockedIp>
{
    public void Configure(EntityTypeBuilder<BlockedIp> builder)
    {
        builder.ToTable("BlockedIps");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.IpAddress).HasMaxLength(64).IsRequired();
        builder.Property(b => b.Reason).HasMaxLength(300);
        builder.Property(b => b.CreatedBy).HasMaxLength(200);
        builder.Property(b => b.CreatedAt).HasConversion(v => v.UtcDateTime, v => new DateTimeOffset(v, TimeSpan.Zero));
        builder.HasIndex(b => b.IpAddress).IsUnique();
    }
}

public class AdminAuditEntryConfiguration : IEntityTypeConfiguration<AdminAuditEntry>
{
    public void Configure(EntityTypeBuilder<AdminAuditEntry> builder)
    {
        builder.ToTable("AdminAudit");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.AdminEmail).HasMaxLength(200);
        builder.Property(a => a.Action).HasMaxLength(60);
        builder.Property(a => a.EntityType).HasMaxLength(60);
        builder.Property(a => a.EntityId).HasMaxLength(80);
        builder.Property(a => a.Detail).HasMaxLength(500);
        builder.Property(a => a.CreatedAt).HasConversion(v => v.UtcDateTime, v => new DateTimeOffset(v, TimeSpan.Zero));
        builder.HasIndex(a => a.CreatedAt);
    }
}
