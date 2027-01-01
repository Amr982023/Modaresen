using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherAreaConfiguration : IEntityTypeConfiguration<TeacherArea>
{
    public void Configure(EntityTypeBuilder<TeacherArea> builder)
    {
        builder.ToTable("TeacherAreas");
        // A teacher covers an area once: the pair is the key.
        builder.HasKey(a => new { a.TeacherId, a.AreaId });
        builder.HasOne(a => a.Area).WithMany().HasForeignKey(a => a.AreaId).OnDelete(DeleteBehavior.Restrict);
    }
}
