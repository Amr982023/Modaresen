using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modaresen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TeacherLessonConfirmation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "StudentConfirmedAt",
                table: "ContactRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TeacherConfirmedAt",
                table: "ContactRequests",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentConfirmedAt",
                table: "ContactRequests");

            migrationBuilder.DropColumn(
                name: "TeacherConfirmedAt",
                table: "ContactRequests");
        }
    }
}
