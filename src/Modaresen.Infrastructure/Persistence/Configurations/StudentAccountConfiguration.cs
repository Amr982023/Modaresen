using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class StudentAccountConfiguration : IEntityTypeConfiguration<StudentAccount>
{
	public void Configure(EntityTypeBuilder<StudentAccount> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<StudentAccount>(builder, "StudentAccounts");
		builder.HasKey((Expression<Func<StudentAccount, object>>)((StudentAccount a) => a.Id));
		builder.Property<string>((Expression<Func<StudentAccount, string>>)((StudentAccount a) => a.Email)).HasMaxLength(200).IsRequired(true);
		builder.Property<bool>((Expression<Func<StudentAccount, bool>>)((StudentAccount a) => a.EmailVerified));
		builder.Property<string>((Expression<Func<StudentAccount, string>>)((StudentAccount a) => a.DisplayName)).HasMaxLength(120).IsRequired(true);
		builder.Property<string>((Expression<Func<StudentAccount, string>>)((StudentAccount a) => a.PasswordHash)).HasMaxLength(200).IsRequired(true);
		builder.Property<DateTimeOffset>((Expression<Func<StudentAccount, DateTimeOffset>>)((StudentAccount a) => a.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.Property<DateTimeOffset?>((Expression<Func<StudentAccount, DateTimeOffset?>>)((StudentAccount a) => a.LastLoginAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.HasIndex((Expression<Func<StudentAccount, object>>)((StudentAccount a) => a.Email)).IsUnique(true);
	}
}
