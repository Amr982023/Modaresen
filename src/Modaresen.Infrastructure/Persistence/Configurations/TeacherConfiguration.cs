using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teachers");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Slug).HasMaxLength(120).IsRequired();
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Headline).HasMaxLength(200);
        builder.Property(t => t.Bio).HasMaxLength(4000);
        builder.Property(t => t.CreatedAt).HasConversion(v => v.UtcDateTime, v => new DateTimeOffset(v, TimeSpan.Zero));

        // Public profile lookup and the directory's default ordering.
        builder.HasIndex(t => t.Slug).IsUnique();
        builder.HasIndex(t => new { t.IsActive, t.RatingAverage });

        builder.HasOne(t => t.HomeArea).WithMany().HasForeignKey(t => t.HomeAreaId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Prices).WithOne().HasForeignKey(p => p.TeacherId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Verifications).WithOne().HasForeignKey(v => v.TeacherId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Areas).WithOne().HasForeignKey(a => a.TeacherId).OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(t => t.Prices).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Verifications).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Areas).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
