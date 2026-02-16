using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LifeNode.Migrations
{
    /// <inheritdoc />
    public partial class AddApprovalAndLocationToMedicalDevice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "MedicalDevices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "MedicalDevices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "MedicalDevices");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "MedicalDevices");
        }
    }
}
