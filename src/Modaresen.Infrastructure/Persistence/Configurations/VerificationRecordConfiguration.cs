using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class VerificationRecordConfiguration : IEntityTypeConfiguration<VerificationRecord>
{
    public void Configure(EntityTypeBuilder<VerificationRecord> builder)
    {
        builder.ToTable("VerificationRecords");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Kind).HasConversion<int>();
        builder.Property(v => v.Detail).HasMaxLength(300);
        builder.Property(v => v.VerifiedAt).HasConversion(v => v.UtcDateTime, v => new DateTimeOffset(v, TimeSpan.Zero));
        builder.HasIndex(v => new { v.TeacherId, v.Kind }).IsUnique();
    }
}
