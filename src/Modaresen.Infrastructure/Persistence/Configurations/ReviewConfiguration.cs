using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
	public void Configure(EntityTypeBuilder<Review> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<Review>(builder, "Reviews");
		builder.HasKey((Expression<Func<Review, object>>)((Review r) => r.Id));
		builder.Property<string>((Expression<Func<Review, string>>)((Review r) => r.Text)).HasMaxLength(1000).IsRequired(true);
		builder.Property<DateTimeOffset>((Expression<Func<Review, DateTimeOffset>>)((Review r) => r.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.HasIndex((Expression<Func<Review, object>>)((Review r) => r.ContactRequestId)).IsUnique(true);
		builder.HasIndex((Expression<Func<Review, object>>)((Review r) => new { r.TeacherId, r.CreatedAt }));
		builder.HasOne<Teacher>((Expression<Func<Review, Teacher>>)null).WithMany((string)null).HasForeignKey((Expression<Func<Review, object>>)((Review r) => r.TeacherId))
			.OnDelete((DeleteBehavior)3);
		builder.HasOne<ContactRequest>((Expression<Func<Review, ContactRequest>>)null).WithMany((string)null).HasForeignKey((Expression<Func<Review, object>>)((Review r) => r.ContactRequestId))
			.OnDelete((DeleteBehavior)1);
	}
}
