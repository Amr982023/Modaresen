using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherAccountConfiguration : IEntityTypeConfiguration<TeacherAccount>
{
	public void Configure(EntityTypeBuilder<TeacherAccount> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<TeacherAccount>(builder, "TeacherAccounts");
		builder.HasKey((Expression<Func<TeacherAccount, object>>)((TeacherAccount a) => a.Id));
		builder.Property<string>((Expression<Func<TeacherAccount, string>>)((TeacherAccount a) => a.Email)).HasMaxLength(200).IsRequired(true);
		builder.Property<bool>((Expression<Func<TeacherAccount, bool>>)((TeacherAccount a) => a.EmailVerified));
		builder.Property<string>((Expression<Func<TeacherAccount, string>>)((TeacherAccount a) => a.PasswordHash)).HasMaxLength(200).IsRequired(true);
		builder.Property<DateTimeOffset>((Expression<Func<TeacherAccount, DateTimeOffset>>)((TeacherAccount a) => a.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.Property<DateTimeOffset?>((Expression<Func<TeacherAccount, DateTimeOffset?>>)((TeacherAccount a) => a.LastLoginAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.HasIndex((Expression<Func<TeacherAccount, object>>)((TeacherAccount a) => a.Email)).IsUnique(true);
		builder.HasIndex((Expression<Func<TeacherAccount, object>>)((TeacherAccount a) => a.TeacherId)).IsUnique(true);
		builder.HasOne<Teacher>((Expression<Func<TeacherAccount, Teacher>>)null).WithMany((string)null).HasForeignKey((Expression<Func<TeacherAccount, object>>)((TeacherAccount a) => a.TeacherId))
			.OnDelete((DeleteBehavior)3);
	}
}
