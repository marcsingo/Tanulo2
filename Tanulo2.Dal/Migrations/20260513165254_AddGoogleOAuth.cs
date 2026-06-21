using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tanulo2.Dal.Migrations
{
    /// <inheritdoc />
    public partial class AddGoogleOAuth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GoogleClientId",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleClientSecret",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleRedirectUri",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleRefreshToken",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoogleClientId",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "GoogleClientSecret",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "GoogleRedirectUri",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "GoogleRefreshToken",
                table: "SystemSettings");
        }
    }
}
