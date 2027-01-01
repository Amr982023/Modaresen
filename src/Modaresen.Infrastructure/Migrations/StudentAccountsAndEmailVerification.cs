using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Modaresen.Infrastructure.Persistence;

namespace Modaresen.Infrastructure.Migrations;

[DbContext(typeof(ModaresenDbContext))]
[Migration("20270101123034_StudentAccountsAndEmailVerification")]
public class StudentAccountsAndEmailVerification : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AddColumn<bool>("EmailVerified", "TeacherAccounts", "boolean", (bool?)null, (int?)null, false, (string)null, false, (object)false, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
		migrationBuilder.CreateTable("StudentAccounts", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uuid", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num = 200;
			OperationBuilder<AddColumnOperation> email = table.Column<string>("character varying(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 120;
			OperationBuilder<AddColumnOperation> displayName = table.Column<string>("character varying(120)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 200;
			return new
			{
				Id = id,
				Email = email,
				DisplayName = displayName,
				PasswordHash = table.Column<string>("character varying(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsActive = table.Column<bool>("boolean", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				EmailVerified = table.Column<bool>("boolean", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				LastLoginAt = table.Column<DateTime>("timestamp with time zone", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_StudentAccounts", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateIndex("IX_StudentAccounts_Email", "StudentAccounts", "Email", (string)null, true, (string)null, (bool[])null);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("StudentAccounts", (string)null);
		migrationBuilder.DropColumn("EmailVerified", "TeacherAccounts", (string)null);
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
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("RowVersion").IsConcurrencyToken(true), "uuid");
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
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("RowVersion").IsConcurrencyToken(true), "uuid");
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
		modelBuilder.Entity("Modaresen.Domain.Entities.IdempotencyRecord", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Key").HasMaxLength(100), "character varying(100)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Method").IsRequired(true).HasMaxLength(10), "character varying(10)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Path").IsRequired(true).HasMaxLength(300), "character varying(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ResponseBody").IsRequired(true), "text");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("StatusCode"), "integer");
			b.HasKey(new string[1] { "Key" });
			b.HasIndex(new string[1] { "CreatedAt" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "IdempotencyRecords", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.Review", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("ContactRequestId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("RowVersion").IsConcurrencyToken(true), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Score"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("StudentUserId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Text").IsRequired(true).HasMaxLength(1000), "character varying(1000)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "ContactRequestId" }).IsUnique(true);
			b.HasIndex(new string[2] { "TeacherId", "CreatedAt" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Reviews", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.StudentAccount", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("DisplayName").IsRequired(true).HasMaxLength(120), "character varying(120)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("EmailVerified"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsActive"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("LastLoginAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PasswordHash").IsRequired(true).HasMaxLength(200), "character varying(200)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "Email" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "StudentAccounts", (string)null);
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
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PhoneNumber").IsRequired(true).HasMaxLength(32), "character varying(32)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("PhoneVisibility"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PhotoUrl").IsRequired(true), "text");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("PublicationStatus"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<double>(b.Property<double>("RatingAverage"), "double precision");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("RejectionReason").IsRequired(true).HasMaxLength(500), "character varying(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ReviewCount"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("ReviewedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ReviewedBy").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("RowVersion").IsConcurrencyToken(true), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(120), "character varying(120)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("YearsExperience"), "integer");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "HomeAreaId" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			b.HasIndex(new string[2] { "IsActive", "RatingAverage" });
			b.HasIndex(new string[3] { "PublicationStatus", "IsActive", "RatingAverage" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Teachers", (string)null);
		});
		modelBuilder.Entity("Modaresen.Domain.Entities.TeacherAccount", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("EmailVerified"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsActive"), "boolean");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("LastLoginAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PasswordHash").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("RowVersion").IsConcurrencyToken(true), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "Email" }).IsUnique(true);
			b.HasIndex(new string[1] { "TeacherId" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "TeacherAccounts", (string)null);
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
		modelBuilder.Entity("Modaresen.Domain.Entities.TeacherVideo", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("Id").ValueGeneratedOnAdd(), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "timestamp with time zone");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Position"), "integer");
			RelationalPropertyBuilderExtensions.HasColumnType<Guid>(b.Property<Guid>("TeacherId"), "uuid");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Title").IsRequired(true).HasMaxLength(200), "character varying(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("VideoId").IsRequired(true).HasMaxLength(20), "character varying(20)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[2] { "TeacherId", "VideoId" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "TeacherVideos", (string)null);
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
		modelBuilder.Entity("Modaresen.Domain.Entities.TeacherAccount", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.Teacher", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "TeacherId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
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
		modelBuilder.Entity("Modaresen.Domain.Entities.TeacherVideo", (Action<EntityTypeBuilder>)delegate(EntityTypeBuilder b)
		{
			b.HasOne("Modaresen.Domain.Entities.Teacher", (string)null).WithMany("Videos").HasForeignKey(new string[1] { "TeacherId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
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
			b.Navigation("Videos");
		});
	}
}
