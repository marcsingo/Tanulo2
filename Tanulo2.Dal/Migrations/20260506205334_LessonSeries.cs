using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tanulo2.Dal.Migrations
{
    /// <inheritdoc />
    public partial class LessonSeries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LessonSeriesId",
                table: "Lessons",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LessonSeries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    DurationInMinutes = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonSeries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_LessonSeriesId",
                table: "Lessons",
                column: "LessonSeriesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_LessonSeries_LessonSeriesId",
                table: "Lessons",
                column: "LessonSeriesId",
                principalTable: "LessonSeries",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_LessonSeries_LessonSeriesId",
                table: "Lessons");

            migrationBuilder.DropTable(
                name: "LessonSeries");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_LessonSeriesId",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "LessonSeriesId",
                table: "Lessons");
        }
    }
}
