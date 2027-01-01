using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherPriceConfiguration : IEntityTypeConfiguration<TeacherPrice>
{
    public void Configure(EntityTypeBuilder<TeacherPrice> builder)
    {
        builder.ToTable("TeacherPrices");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.PricePerHour).HasPrecision(10, 2);

        // Price is per teacher + subject + grade + area + mode: exactly one row each.
        builder.HasIndex(p => new { p.TeacherId, p.SubjectId, p.GradeId, p.AreaId, p.Mode }).IsUnique();

        // The filter path: subject + grade + area + mode, then price.
        builder.HasIndex(p => new { p.SubjectId, p.GradeId, p.AreaId, p.Mode, p.PricePerHour });

        builder.HasOne(p => p.Subject).WithMany().HasForeignKey(p => p.SubjectId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.Grade).WithMany().HasForeignKey(p => p.GradeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.Area).WithMany().HasForeignKey(p => p.AreaId).OnDelete(DeleteBehavior.Restrict);
    }
}
