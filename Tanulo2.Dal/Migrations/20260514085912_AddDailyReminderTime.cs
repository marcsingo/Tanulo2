using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tanulo2.Dal.Migrations
{
    /// <inheritdoc />
    public partial class AddDailyReminderTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeOnly>(
                name: "DailyReminderTime",
                table: "SystemSettings",
                type: "time",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DailyReminderTime",
                table: "SystemSettings");
        }
    }
}
