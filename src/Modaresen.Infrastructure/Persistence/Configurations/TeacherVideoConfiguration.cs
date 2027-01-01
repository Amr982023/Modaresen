using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherVideoConfiguration : IEntityTypeConfiguration<TeacherVideo>
{
	public void Configure(EntityTypeBuilder<TeacherVideo> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<TeacherVideo>(builder, "TeacherVideos");
		builder.HasKey((Expression<Func<TeacherVideo, object>>)((TeacherVideo v) => v.Id));
		builder.Property<string>((Expression<Func<TeacherVideo, string>>)((TeacherVideo v) => v.VideoId)).HasMaxLength(20).IsRequired(true);
		builder.Property<string>((Expression<Func<TeacherVideo, string>>)((TeacherVideo v) => v.Title)).HasMaxLength(200);
		builder.Property<DateTimeOffset>((Expression<Func<TeacherVideo, DateTimeOffset>>)((TeacherVideo v) => v.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.HasIndex((Expression<Func<TeacherVideo, object>>)((TeacherVideo v) => new { v.TeacherId, v.VideoId })).IsUnique(true);
	}
}
