using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Modaresen.Infrastructure.Persistence;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace Modaresen.Infrastructure.Migrations;

[DbContext(typeof(ModaresenDbContext))]
[Migration("20270101114519_InitialPostgres")]
public class InitialPostgres : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("AdminAudit", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id12 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num14 = 200;
			OperationBuilder<AddColumnOperation> adminEmail = table.Column<string>("character varying(200)", (bool?)null, num14, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num14 = 60;
			OperationBuilder<AddColumnOperation> action = table.Column<string>("character varying(60)", (bool?)null, num14, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num14 = 60;
			OperationBuilder<AddColumnOperation> entityType = table.Column<string>("character varying(60)", (bool?)null, num14, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num14 = 80;
			OperationBuilder<AddColumnOperation> entityId = table.Column<string>("character varying(80)", (bool?)null, num14, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num14 = 500;
			return new
			{
				Id = id12,
				AdminEmail = adminEmail,
				Action = action,
				EntityType = entityType,
				EntityId = entityId,
				Detail = table.Column<string>("character varying(500)", (bool?)null, num14, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AdminAudit", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("AdminUsers", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id11 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num13 = 200;
			OperationBuilder<AddColumnOperation> email = table.Column<string>("character varying(200)", (bool?)null, num13, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num13 = 200;
			OperationBuilder<AddColumnOperation> passwordHash = table.Column<string>("character varying(200)", (bool?)null, num13, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num13 = 120;
			return new
			{
				Id = id11,
				Email = email,
				PasswordHash = passwordHash,
				DisplayName = table.Column<string>("character varying(120)", (bool?)null, num13, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsActive = table.Column<bool>("boolean", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				LastLoginAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AdminUsers", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("Areas", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id10 = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("Npgsql:ValueGenerationStrategy", (object)(NpgsqlValueGenerationStrategy)4);
			int? num12 = 120;
			OperationBuilder<AddColumnOperation> name4 = table.Column<string>("character varying(120)", (bool?)null, num12, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num12 = 60;
			return new
			{
				Id = id10,
				Name = name4,
				Slug = table.Column<string>("character varying(60)", (bool?)null, num12, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Areas", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("BlockedIps", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id9 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num11 = 64;
			OperationBuilder<AddColumnOperation> ipAddress = table.Column<string>("character varying(64)", (bool?)null, num11, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num11 = 300;
			OperationBuilder<AddColumnOperation> reason = table.Column<string>("character varying(300)", (bool?)null, num11, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num11 = 200;
			return new
			{
				Id = id9,
				IpAddress = ipAddress,
				Reason = reason,
				CreatedBy = table.Column<string>("character varying(200)", (bool?)null, num11, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_BlockedIps", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("Grades", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id8 = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("Npgsql:ValueGenerationStrategy", (object)(NpgsqlValueGenerationStrategy)4);
			int? num10 = 120;
			OperationBuilder<AddColumnOperation> name3 = table.Column<string>("character varying(120)", (bool?)null, num10, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num10 = 60;
			OperationBuilder<AddColumnOperation> slug2 = table.Column<string>("character varying(60)", (bool?)null, num10, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num10 = 30;
			return new
			{
				Id = id8,
				Name = name3,
				Slug = slug2,
				Stage = table.Column<string>("character varying(30)", (bool?)null, num10, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				SortOrder = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Grades", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("Subjects", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id7 = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("Npgsql:ValueGenerationStrategy", (object)(NpgsqlValueGenerationStrategy)4);
			int? num9 = 120;
			OperationBuilder<AddColumnOperation> name2 = table.Column<string>("character varying(120)", (bool?)null, num9, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num9 = 60;
			return new
			{
				Id = id7,
				Name = name2,
				Slug = table.Column<string>("character varying(60)", (bool?)null, num9, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Subjects", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("Teachers", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id6 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num8 = 120;
			OperationBuilder<AddColumnOperation> slug = table.Column<string>("character varying(120)", (bool?)null, num8, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num8 = 200;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("character varying(200)", (bool?)null, num8, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num8 = 200;
			OperationBuilder<AddColumnOperation> headline = table.Column<string>("character varying(200)", (bool?)null, num8, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> photoUrl = table.Column<string>("text", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> coverUrl = table.Column<string>("text", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num8 = 4000;
			return new
			{
				Id = id6,
				Slug = slug,
				Name = name,
				Headline = headline,
				PhotoUrl = photoUrl,
				CoverUrl = coverUrl,
				Bio = table.Column<string>("character varying(4000)", (bool?)null, num8, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				HomeAreaId = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				YearsExperience = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsAvailableNow = table.Column<bool>("boolean", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsActive = table.Column<bool>("boolean", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsDeleted = table.Column<bool>("boolean", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				RatingAverage = table.Column<double>("double precision", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ReviewCount = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ConfirmedSessions = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Teachers", x => (object)x.Id);
			table.ForeignKey("FK_Teachers_Areas_HomeAreaId", x => (object)x.HomeAreaId, "Areas", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
		}, (string)null);
		migrationBuilder.CreateTable("ContactRequests", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id5 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> teacherId5 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> studentUserId2 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num7 = 120;
			return new
			{
				Id = id5,
				TeacherId = teacherId5,
				StudentUserId = studentUserId2,
				StudentName = table.Column<string>("character varying(120)", (bool?)null, num7, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				SubjectId = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				GradeId = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				AreaId = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				Mode = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				Status = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				AcceptedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ConfirmedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ClosedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_ContactRequests", x => (object)x.Id);
			table.ForeignKey("FK_ContactRequests_Teachers_TeacherId", x => (object)x.TeacherId, "Teachers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("FeeCharges", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id4 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> teacherId4 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num5 = 20;
			OperationBuilder<AddColumnOperation> periodLabel = table.Column<string>("character varying(20)", (bool?)null, num5, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num5 = 18;
			int? num6 = 2;
			OperationBuilder<AddColumnOperation> amount = table.Column<decimal>("numeric(18,2)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, num5, num6, (bool?)null);
			OperationBuilder<AddColumnOperation> status = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> createdAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> dueAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> paidAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num6 = 500;
			return new
			{
				Id = id4,
				TeacherId = teacherId4,
				PeriodLabel = periodLabel,
				Amount = amount,
				Status = status,
				CreatedAt = createdAt,
				DueAt = dueAt,
				PaidAt = paidAt,
				Note = table.Column<string>("character varying(500)", (bool?)null, num6, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_FeeCharges", x => (object)x.Id);
			table.ForeignKey("FK_FeeCharges_Teachers_TeacherId", x => (object)x.TeacherId, "Teachers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("TeacherAreas", (ColumnsBuilder table) => new
		{
			TeacherId = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			AreaId = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_TeacherAreas", x => (object)new { x.TeacherId, x.AreaId });
			table.ForeignKey("FK_TeacherAreas_Areas_AreaId", x => (object)x.AreaId, "Areas", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
			table.ForeignKey("FK_TeacherAreas_Teachers_TeacherId", x => (object)x.TeacherId, "Teachers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("TeacherPrices", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id3 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> teacherId3 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> subjectId = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> gradeId = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> areaId = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> mode = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num3 = 10;
			int? num4 = 2;
			return new
			{
				Id = id3,
				TeacherId = teacherId3,
				SubjectId = subjectId,
				GradeId = gradeId,
				AreaId = areaId,
				Mode = mode,
				PricePerHour = table.Column<decimal>("numeric(10,2)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, num3, num4, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_TeacherPrices", x => (object)x.Id);
			table.ForeignKey("FK_TeacherPrices_Areas_AreaId", x => (object)x.AreaId, "Areas", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
			table.ForeignKey("FK_TeacherPrices_Grades_GradeId", x => (object)x.GradeId, "Grades", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
			table.ForeignKey("FK_TeacherPrices_Subjects_SubjectId", x => (object)x.SubjectId, "Subjects", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
			table.ForeignKey("FK_TeacherPrices_Teachers_TeacherId", x => (object)x.TeacherId, "Teachers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("VerificationRecords", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id2 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> teacherId2 = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> kind = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num2 = 300;
			return new
			{
				Id = id2,
				TeacherId = teacherId2,
				Kind = kind,
				Detail = table.Column<string>("character varying(300)", (bool?)null, num2, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsVerified = table.Column<bool>("boolean", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				VerifiedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_VerificationRecords", x => (object)x.Id);
			table.ForeignKey("FK_VerificationRecords_Teachers_TeacherId", x => (object)x.TeacherId, "Teachers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("Reviews", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> teacherId = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> contactRequestId = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> studentUserId = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> score = table.Column<int>("integer", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num = 1000;
			return new
			{
				Id = id,
				TeacherId = teacherId,
				ContactRequestId = contactRequestId,
				StudentUserId = studentUserId,
				Score = score,
				Text = table.Column<string>("character varying(1000)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Reviews", x => (object)x.Id);
			table.ForeignKey("FK_Reviews_ContactRequests_ContactRequestId", x => (object)x.ContactRequestId, "ContactRequests", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
			table.ForeignKey("FK_Reviews_Teachers_TeacherId", x => (object)x.TeacherId, "Teachers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateIndex("IX_AdminAudit_CreatedAt", "AdminAudit", "CreatedAt", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_AdminUsers_Email", "AdminUsers", "Email", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Areas_Slug", "Areas", "Slug", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_BlockedIps_IpAddress", "BlockedIps", "IpAddress", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_ContactRequests_StudentUserId_Status", "ContactRequests", new string[2] { "StudentUserId", "Status" }, (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_ContactRequests_TeacherId_StudentUserId_Status", "ContactRequests", new string[3] { "TeacherId", "StudentUserId", "Status" }, (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_FeeCharges_PeriodLabel_Status", "FeeCharges", new string[2] { "PeriodLabel", "Status" }, (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_FeeCharges_TeacherId_PeriodLabel", "FeeCharges", new string[2] { "TeacherId", "PeriodLabel" }, (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Grades_Slug", "Grades", "Slug", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Reviews_ContactRequestId", "Reviews", "ContactRequestId", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Reviews_TeacherId_CreatedAt", "Reviews", new string[2] { "TeacherId", "CreatedAt" }, (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Subjects_Slug", "Subjects", "Slug", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_TeacherAreas_AreaId", "TeacherAreas", "AreaId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_TeacherPrices_AreaId", "TeacherPrices", "AreaId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_TeacherPrices_GradeId", "TeacherPrices", "GradeId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_TeacherPrices_SubjectId_GradeId_AreaId_Mode_PricePerHour", "TeacherPrices", new string[5] { "SubjectId", "GradeId", "AreaId", "Mode", "PricePerHour" }, (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_TeacherPrices_TeacherId_SubjectId_GradeId_AreaId_Mode", "TeacherPrices", new string[5] { "TeacherId", "SubjectId", "GradeId", "AreaId", "Mode" }, (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Teachers_HomeAreaId", "Teachers", "HomeAreaId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Teachers_IsActive_RatingAverage", "Teachers", new string[2] { "IsActive", "RatingAverage" }, (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Teachers_Slug", "Teachers", "Slug", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_VerificationRecords_TeacherId_Kind", "VerificationRecords", new string[2] { "TeacherId", "Kind" }, (string)null, true, (string)null, (bool[])null);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("AdminAudit", (string)null);
		migrationBuilder.DropTable("AdminUsers", (string)null);
		migrationBuilder.DropTable("BlockedIps", (string)null);
		migrationBuilder.DropTable("FeeCharges", (string)null);
		migrationBuilder.DropTable("Reviews", (string)null);
		migrationBuilder.DropTable("TeacherAreas", (string)null);
		migrationBuilder.DropTable("TeacherPrices", (string)null);
		migrationBuilder.DropTable("VerificationRecords", (string)null);
		migrationBuilder.DropTable("ContactRequests", (string)null);
		migrationBuilder.DropTable("Grades", (string)null);
		migrationBuilder.DropTable("Subjects", (string)null);
		migrationBuilder.DropTable("Teachers", (string)null);
		migrationBuilder.DropTable("Areas", (string)null);
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", (object)"8.0.11").HasAnnotation("Relational:MaxIdentifierLength", (object)63);
		NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);
		modelBuilder.Entity("Modaresen.Domain.Entities.AdminAuditEntry", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Action").IsRequired(true).HasMaxLength(60), "character varying(60)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AdminEmail").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Detail").IsRequired(true).HasMaxLength(500), "character varying(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("EntityId").IsRequired(true).HasMaxLength(80), "character varying(80)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("EntityType").IsRequired(true).HasMaxLength(60), "character varying(60)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "CreatedAt" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AdminAudit", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.AdminUser", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName").IsRequired(true).HasMaxLength(120), "character varying(120)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsActive"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("LastLoginAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PasswordHash").IsRequired(true).HasMaxLength(200), "character varying(200)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "Email" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AdminUsers", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Area", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "integer");
			NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn<int>(b.Property<int>("Id"));
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").IsRequired(true).HasMaxLength(120), "character varying(120)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(60), "character varying(60)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Areas", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.BlockedIp", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("CreatedBy").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("IpAddress").IsRequired(true).HasMaxLength(64), "character varying(64)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Reason").IsRequired(true).HasMaxLength(300), "character varying(300)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "IpAddress" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "BlockedIps", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.ContactRequest", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("AcceptedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AreaId"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("ClosedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("ConfirmedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("GradeId"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Mode"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Status"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("StudentName").IsRequired(true).HasMaxLength(120), "character varying(120)");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("StudentUserId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("SubjectId"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[2] { "StudentUserId", "Status" });
			b.HasIndex(new string[3] { "TeacherId", "StudentUserId", "Status" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "ContactRequests", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.FeeCharge", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(b.Property<decimal>("Amount").HasPrecision(18, 2), "numeric(18,2)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("DueAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Note").IsRequired(true).HasMaxLength(500), "character varying(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("PaidAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PeriodLabel").IsRequired(true).HasMaxLength(20), "character varying(20)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Status"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[2] { "PeriodLabel", "Status" });
			b.HasIndex(new string[2] { "TeacherId", "PeriodLabel" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "FeeCharges", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Grade", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "integer");
			NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn<int>(b.Property<int>("Id"));
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").IsRequired(true).HasMaxLength(120), "character varying(120)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(60), "character varying(60)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("SortOrder"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Stage").IsRequired(true).HasMaxLength(30), "character varying(30)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Grades", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Review", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("ContactRequestId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Score"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("StudentUserId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Text").IsRequired(true).HasMaxLength(1000), "character varying(1000)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "ContactRequestId" }).IsUnique(true);
			b.HasIndex(new string[2] { "TeacherId", "CreatedAt" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Reviews", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Subject", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "integer");
			NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn<int>(b.Property<int>("Id"));
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").IsRequired(true).HasMaxLength(120), "character varying(120)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(60), "character varying(60)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Subjects", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Teacher", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Bio").IsRequired(true).HasMaxLength(4000), "character varying(4000)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ConfirmedSessions"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("CoverUrl").IsRequired(true), "text");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Headline").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("HomeAreaId"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsActive"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsAvailableNow"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsDeleted"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PhotoUrl").IsRequired(true), "text");
			RelationalPropertyBuilderExtensions.HasColumnType<double>(b.Property<double>("RatingAverage"), "double precision");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ReviewCount"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(120), "character varying(120)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("YearsExperience"), "integer");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "HomeAreaId" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			b.HasIndex(new string[2] { "IsActive", "RatingAverage" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Teachers", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.TeacherArea", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AreaId"), "integer");
			b.HasKey(new string[2] { "TeacherId", "AreaId" });
			b.HasIndex(new string[1] { "AreaId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "TeacherAreas", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.TeacherPrice", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AreaId"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("GradeId"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Mode"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(b.Property<decimal>("PricePerHour").HasPrecision(10, 2), "numeric(10,2)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("SubjectId"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "AreaId" });
			b.HasIndex(new string[1] { "GradeId" });
			b.HasIndex(new string[5] { "SubjectId", "GradeId", "AreaId", "Mode", "PricePerHour" });
			b.HasIndex(new string[5] { "TeacherId", "SubjectId", "GradeId", "AreaId", "Mode" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "TeacherPrices", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.VerificationRecord", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Detail").IsRequired(true).HasMaxLength(300), "character varying(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsVerified"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Kind"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("VerifiedAt"), "timestamp with time zone");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[2] { "TeacherId", "Kind" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "VerificationRecords", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.ContactRequest", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.Teacher", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "TeacherId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.FeeCharge", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.Teacher", "Teacher").WithMany((string)null).HasForeignKey(new string[1] { "TeacherId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("Teacher");
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Review", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.ContactRequest", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "ContactRequestId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.HasOne("Modaresen.Domain.Entities.Teacher", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "TeacherId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Teacher", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.Area", "HomeArea").WithMany((string)null).HasForeignKey(new string[1] { "HomeAreaId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.Navigation("HomeArea");
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.TeacherArea", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.Area", "Area").WithMany((string)null).HasForeignKey(new string[1] { "AreaId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.HasOne("Modaresen.Domain.Entities.Teacher", (string)null).WithMany("Areas").HasForeignKey(new string[1] { "TeacherId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("Area");
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.TeacherPrice", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.Area", "Area").WithMany((string)null).HasForeignKey(new string[1] { "AreaId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.HasOne("Modaresen.Domain.Entities.Grade", "Grade").WithMany((string)null).HasForeignKey(new string[1] { "GradeId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.HasOne("Modaresen.Domain.Entities.Subject", "Subject").WithMany((string)null).HasForeignKey(new string[1] { "SubjectId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.HasOne("Modaresen.Domain.Entities.Teacher", (string)null).WithMany("Prices").HasForeignKey(new string[1] { "TeacherId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("Area");
			b.Navigation("Grade");
			b.Navigation("Subject");
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.VerificationRecord", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.Teacher", (string)null).WithMany("Verifications").HasForeignKey(new string[1] { "TeacherId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Teacher", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.Navigation("Areas");
			b.Navigation("Prices");
			b.Navigation("Verifications");
		});
	}
}
