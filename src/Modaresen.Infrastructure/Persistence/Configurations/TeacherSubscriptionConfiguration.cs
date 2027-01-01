using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherSubscriptionConfiguration : IEntityTypeConfiguration<TeacherSubscription>
{
	public void Configure(EntityTypeBuilder<TeacherSubscription> builder)
	{
		builder.ToTable("TeacherSubscriptions");
		builder.HasKey(s => s.Id);
		builder.Property(s => s.PlanName).HasMaxLength(120).IsRequired();
		builder.Property(s => s.PricePaid).HasPrecision(18, 2);
		builder.Property(s => s.PaymentReference).HasMaxLength(120);
		builder.Property(s => s.Note).HasMaxLength(500);
		builder.Property(s => s.ConfirmedBy).HasMaxLength(200);
		builder.Property(s => s.Status).HasConversion<int>();
		builder.Property(s => s.CreatedAt).HasConversion(
			v => v.UtcDateTime,
			v => new DateTimeOffset(v, TimeSpan.Zero));
		builder.Property(s => s.ActivatedAt).HasConversion(
			v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
			v => v.HasValue ? new DateTimeOffset(v.Value, TimeSpan.Zero) : (DateTimeOffset?)null);
		builder.Property(s => s.ExpiresAt).HasConversion(
			v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
			v => v.HasValue ? new DateTimeOffset(v.Value, TimeSpan.Zero) : (DateTimeOffset?)null);
		builder.HasIndex(s => new { s.TeacherId, s.Status });
		builder.HasIndex(s => s.ExpiresAt);
		builder.HasOne<Teacher>().WithMany().HasForeignKey(s => s.TeacherId).OnDelete(DeleteBehavior.Cascade);
	}
}
