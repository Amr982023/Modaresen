using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Text).HasMaxLength(1000).IsRequired();
        builder.Property(r => r.CreatedAt).HasConversion(v => v.UtcDateTime, v => new DateTimeOffset(v, TimeSpan.Zero));

        // One review per confirmed interaction, enforced by the database as well as the domain.
        builder.HasIndex(r => r.ContactRequestId).IsUnique();
        builder.HasIndex(r => new { r.TeacherId, r.CreatedAt });

        builder.HasOne<Teacher>().WithMany().HasForeignKey(r => r.TeacherId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<ContactRequest>().WithMany().HasForeignKey(r => r.ContactRequestId).OnDelete(DeleteBehavior.Restrict);
    }
}
