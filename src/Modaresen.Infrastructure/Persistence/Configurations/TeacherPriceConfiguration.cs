using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherPriceConfiguration : IEntityTypeConfiguration<TeacherPrice>
{
	public void Configure(EntityTypeBuilder<TeacherPrice> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<TeacherPrice>(builder, "TeacherPrices");
		builder.HasKey((Expression<Func<TeacherPrice, object>>)((TeacherPrice p) => p.Id));
		builder.Property<decimal>((Expression<Func<TeacherPrice, decimal>>)((TeacherPrice p) => p.PricePerHour)).HasPrecision(10, 2);
		builder.HasIndex((Expression<Func<TeacherPrice, object>>)((TeacherPrice p) => new { p.TeacherId, p.SubjectId, p.GradeId, p.AreaId, p.Mode })).IsUnique(true);
		builder.HasIndex((Expression<Func<TeacherPrice, object>>)((TeacherPrice p) => new { p.SubjectId, p.GradeId, p.AreaId, p.Mode, p.PricePerHour }));
		builder.HasOne<Subject>((Expression<Func<TeacherPrice, Subject>>)((TeacherPrice p) => p.Subject)).WithMany((string)null).HasForeignKey((Expression<Func<TeacherPrice, object>>)((TeacherPrice p) => p.SubjectId))
			.OnDelete((DeleteBehavior)1);
		builder.HasOne<Grade>((Expression<Func<TeacherPrice, Grade>>)((TeacherPrice p) => p.Grade)).WithMany((string)null).HasForeignKey((Expression<Func<TeacherPrice, object>>)((TeacherPrice p) => p.GradeId))
			.OnDelete((DeleteBehavior)1);
		builder.HasOne<Area>((Expression<Func<TeacherPrice, Area>>)((TeacherPrice p) => p.Area)).WithMany((string)null).HasForeignKey((Expression<Func<TeacherPrice, object>>)((TeacherPrice p) => p.AreaId))
			.OnDelete((DeleteBehavior)1);
	}
}
