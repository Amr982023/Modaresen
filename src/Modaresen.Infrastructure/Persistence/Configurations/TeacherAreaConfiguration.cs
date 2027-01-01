using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class TeacherAreaConfiguration : IEntityTypeConfiguration<TeacherArea>
{
	public void Configure(EntityTypeBuilder<TeacherArea> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<TeacherArea>(builder, "TeacherAreas");
		builder.HasKey((Expression<Func<TeacherArea, object>>)((TeacherArea a) => new { a.TeacherId, a.AreaId }));
		builder.HasOne<Area>((Expression<Func<TeacherArea, Area>>)((TeacherArea a) => a.Area)).WithMany((string)null).HasForeignKey((Expression<Func<TeacherArea, object>>)((TeacherArea a) => a.AreaId))
			.OnDelete((DeleteBehavior)1);
	}
}
