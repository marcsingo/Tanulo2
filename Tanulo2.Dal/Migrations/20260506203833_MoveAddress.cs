using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tanulo2.Dal.Migrations
{
    /// <inheritdoc />
    public partial class MoveAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PersonInfo_Address_City",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PersonInfo_Address_Street",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PersonInfo_Address_ZipCode",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PersonInfo_Address_City",
                table: "Relatives");

            migrationBuilder.DropColumn(
                name: "PersonInfo_Address_Street",
                table: "Relatives");

            migrationBuilder.DropColumn(
                name: "PersonInfo_Address_ZipCode",
                table: "Relatives");

            migrationBuilder.AddColumn<string>(
                name: "Address_City",
                table: "BillingAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_Street",
                table: "BillingAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_ZipCode",
                table: "BillingAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address_City",
                table: "BillingAccounts");

            migrationBuilder.DropColumn(
                name: "Address_Street",
                table: "BillingAccounts");

            migrationBuilder.DropColumn(
                name: "Address_ZipCode",
                table: "BillingAccounts");

            migrationBuilder.AddColumn<string>(
                name: "PersonInfo_Address_City",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonInfo_Address_Street",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonInfo_Address_ZipCode",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonInfo_Address_City",
                table: "Relatives",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonInfo_Address_Street",
                table: "Relatives",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonInfo_Address_ZipCode",
                table: "Relatives",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
