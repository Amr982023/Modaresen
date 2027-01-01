using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
	public void Configure(EntityTypeBuilder<Teacher> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<Teacher>(builder, "Teachers");
		builder.HasKey((Expression<Func<Teacher, object>>)((Teacher t) => t.Id));
		builder.Property<string>((Expression<Func<Teacher, string>>)((Teacher t) => t.Slug)).HasMaxLength(120).IsRequired(true);
		builder.Property<string>((Expression<Func<Teacher, string>>)((Teacher t) => t.Name)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<Teacher, string>>)((Teacher t) => t.Headline)).HasMaxLength(200);
		builder.Property<string>((Expression<Func<Teacher, string>>)((Teacher t) => t.Bio)).HasMaxLength(4000);
		builder.Property<string>((Expression<Func<Teacher, string>>)((Teacher t) => t.PhoneNumber)).HasMaxLength(32);
		builder.Property<PhoneVisibility>((Expression<Func<Teacher, PhoneVisibility>>)((Teacher t) => t.PhoneVisibility)).HasConversion<int>();
		builder.Property<PublicationStatus>((Expression<Func<Teacher, PublicationStatus>>)((Teacher t) => t.PublicationStatus)).HasConversion<int>();
		builder.Property<string>((Expression<Func<Teacher, string>>)((Teacher t) => t.RejectionReason)).HasMaxLength(500);
		builder.Property<string>((Expression<Func<Teacher, string>>)((Teacher t) => t.ReviewedBy)).HasMaxLength(200);
		builder.Property<DateTimeOffset?>((Expression<Func<Teacher, DateTimeOffset?>>)((Teacher t) => t.ReviewedAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.HasIndex((Expression<Func<Teacher, object>>)((Teacher t) => new { t.PublicationStatus, t.IsActive, t.RatingAverage }));
		builder.Property<DateTimeOffset>((Expression<Func<Teacher, DateTimeOffset>>)((Teacher t) => t.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.HasIndex((Expression<Func<Teacher, object>>)((Teacher t) => t.Slug)).IsUnique(true);
		builder.HasIndex((Expression<Func<Teacher, object>>)((Teacher t) => new { t.IsActive, t.RatingAverage }));
		builder.HasOne<Area>((Expression<Func<Teacher, Area>>)((Teacher t) => t.HomeArea)).WithMany((string)null).HasForeignKey((Expression<Func<Teacher, object>>)((Teacher t) => t.HomeAreaId))
			.OnDelete((DeleteBehavior)1);
		builder.HasMany<TeacherPrice>((Expression<Func<Teacher, IEnumerable<TeacherPrice>>>)((Teacher t) => t.Prices)).WithOne((string)null).HasForeignKey((Expression<Func<TeacherPrice, object>>)((TeacherPrice p) => p.TeacherId))
			.OnDelete((DeleteBehavior)3);
		builder.HasMany<VerificationRecord>((Expression<Func<Teacher, IEnumerable<VerificationRecord>>>)((Teacher t) => t.Verifications)).WithOne((string)null).HasForeignKey((Expression<Func<VerificationRecord, object>>)((VerificationRecord v) => v.TeacherId))
			.OnDelete((DeleteBehavior)3);
		builder.HasMany<TeacherArea>((Expression<Func<Teacher, IEnumerable<TeacherArea>>>)((Teacher t) => t.Areas)).WithOne((string)null).HasForeignKey((Expression<Func<TeacherArea, object>>)((TeacherArea a) => a.TeacherId))
			.OnDelete((DeleteBehavior)3);
		builder.Navigation<IReadOnlyCollection<TeacherPrice>>((Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)).UsePropertyAccessMode((PropertyAccessMode)0);
		builder.Navigation<IReadOnlyCollection<VerificationRecord>>((Expression<Func<Teacher, IReadOnlyCollection<VerificationRecord>>>)((Teacher t) => t.Verifications)).UsePropertyAccessMode((PropertyAccessMode)0);
		builder.Navigation<IReadOnlyCollection<TeacherArea>>((Expression<Func<Teacher, IReadOnlyCollection<TeacherArea>>>)((Teacher t) => t.Areas)).UsePropertyAccessMode((PropertyAccessMode)0);
		builder.HasMany<TeacherVideo>((Expression<Func<Teacher, IEnumerable<TeacherVideo>>>)((Teacher t) => t.Videos)).WithOne((string)null).HasForeignKey((Expression<Func<TeacherVideo, object>>)((TeacherVideo v) => v.TeacherId))
			.OnDelete((DeleteBehavior)3);
		builder.Navigation<IReadOnlyCollection<TeacherVideo>>((Expression<Func<Teacher, IReadOnlyCollection<TeacherVideo>>>)((Teacher t) => t.Videos)).UsePropertyAccessMode((PropertyAccessMode)0);
	}
}
