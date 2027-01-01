using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
{
	public void Configure(EntityTypeBuilder<AdminUser> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<AdminUser>(builder, "AdminUsers");
		builder.HasKey((Expression<Func<AdminUser, object>>)((AdminUser u) => u.Id));
		builder.Property<string>((Expression<Func<AdminUser, string>>)((AdminUser u) => u.Email)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<AdminUser, string>>)((AdminUser u) => u.PasswordHash)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<AdminUser, string>>)((AdminUser u) => u.DisplayName)).HasMaxLength(120);
		builder.Property<DateTimeOffset>((Expression<Func<AdminUser, DateTimeOffset>>)((AdminUser u) => u.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.Property<DateTimeOffset?>((Expression<Func<AdminUser, DateTimeOffset?>>)((AdminUser u) => u.LastLoginAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.HasIndex((Expression<Func<AdminUser, object>>)((AdminUser u) => u.Email)).IsUnique(true);
	}
}
