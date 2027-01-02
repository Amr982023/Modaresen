using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherDocumentConfiguration : IEntityTypeConfiguration<TeacherDocument>
{
	public void Configure(EntityTypeBuilder<TeacherDocument> builder)
	{
		builder.ToTable("TeacherDocuments");
		builder.HasKey(d => d.Id);
		builder.Property(d => d.Kind).HasConversion<int>();
		builder.Property(d => d.Status).HasConversion<int>();
		builder.Property(d => d.OriginalName).HasMaxLength(260).IsRequired();
		builder.Property(d => d.StoredName).HasMaxLength(120).IsRequired();
		builder.Property(d => d.ContentType).HasMaxLength(120).IsRequired();
		builder.Property(d => d.ReviewNote).HasMaxLength(500);
		builder.Property(d => d.SizeBytes);
		builder.Property(d => d.UploadedAt).HasConversion<System.DateTime>(v => v.UtcDateTime, v => new System.DateTimeOffset(v, System.TimeSpan.Zero));
		builder.Property(d => d.ReviewedAt).HasConversion<System.DateTime?>(v => v.HasValue ? v.Value.UtcDateTime : (System.DateTime?)null, v => v.HasValue ? new System.DateTimeOffset(v.Value, System.TimeSpan.Zero) : (System.DateTimeOffset?)null);
		builder.HasIndex(d => new { d.TeacherId, d.Kind });
		builder.HasIndex(d => d.Status);
		builder.HasOne<Teacher>().WithMany().HasForeignKey(d => d.TeacherId).OnDelete(DeleteBehavior.Cascade);
	}
}
