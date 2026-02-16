using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LifeNode.Migrations
{
    /// <inheritdoc />
    public partial class AddBloodDonationModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BloodRequests_AspNetUsers_UserId",
                table: "BloodRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalDevices_AspNetUsers_OwnerId",
                table: "MedicalDevices");

            migrationBuilder.RenameColumn(
                name: "HospitalName",
                table: "BloodRequests",
                newName: "Urgency");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "BloodRequests",
                newName: "Location");

            migrationBuilder.AlterColumn<string>(
                name: "OwnerId",
                table: "MedicalDevices",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "MedicalDevices",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "BloodRequests",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "BloodRequests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CaseDetails",
                table: "BloodRequests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "BloodRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RequiredUnits",
                table: "BloodRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_BloodRequests_AspNetUsers_UserId",
                table: "BloodRequests",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalDevices_AspNetUsers_OwnerId",
                table: "MedicalDevices",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BloodRequests_AspNetUsers_UserId",
                table: "BloodRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalDevices_AspNetUsers_OwnerId",
                table: "MedicalDevices");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "BloodRequests");

            migrationBuilder.DropColumn(
                name: "RequiredUnits",
                table: "BloodRequests");

            migrationBuilder.RenameColumn(
                name: "Urgency",
                table: "BloodRequests",
                newName: "HospitalName");

            migrationBuilder.RenameColumn(
                name: "Location",
                table: "BloodRequests",
                newName: "City");

            migrationBuilder.AlterColumn<string>(
                name: "OwnerId",
                table: "MedicalDevices",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "MedicalDevices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "BloodRequests",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "BloodRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CaseDetails",
                table: "BloodRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BloodRequests_AspNetUsers_UserId",
                table: "BloodRequests",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalDevices_AspNetUsers_OwnerId",
                table: "MedicalDevices",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
