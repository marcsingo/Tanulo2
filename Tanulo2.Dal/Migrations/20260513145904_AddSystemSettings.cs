using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tanulo2.Dal.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DefaultLessonDuration = table.Column<int>(type: "int", nullable: false),
                    DefaultLessonPrice = table.Column<int>(type: "int", nullable: false),
                    DefaultAbsentMustPay = table.Column<bool>(type: "bit", nullable: false),
                    NotificationEmailSubject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotificationEmailBody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentNotificationSubject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentNotificationBody = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CalendarLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SystemSettingsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalendarLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalendarLinks_SystemSettings_SystemSettingsId",
                        column: x => x.SystemSettingsId,
                        principalTable: "SystemSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CalendarLinks_SystemSettingsId",
                table: "CalendarLinks",
                column: "SystemSettingsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalendarLinks");

            migrationBuilder.DropTable(
                name: "SystemSettings");
        }
    }
}
