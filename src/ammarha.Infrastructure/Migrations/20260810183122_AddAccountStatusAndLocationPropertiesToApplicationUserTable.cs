using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ammarha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountStatusAndLocationPropertiesToApplicationUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Location",
                table: "Technicians");

            migrationBuilder.AddColumn<string>(
                name: "AccountStatus",
                table: "AspNetUsers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "AspNetUsers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AccountStatus", "ConcurrencyStamp", "Email", "EmailConfirmationRetryCount", "EmailConfirmed", "FullName", "LastEmailSentOn", "LastLogin", "Location", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfilePictureUrl", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "8e445865-a24d-4543-a6c6-9443d048cdb9", 0, "Active", "04e708e7-57c2-4178-8d50-7cb9e84e0ef9", "admin@ammarha.com", 0, true, "System Admin", null, null, null, false, null, "ADMIN@AMMARHA.COM", "ADMIN@AMMARHA.COM", "AQAAAAIAAYagAAAAEDtcvSgODBVWd4qsgD3WH1+qXOUcz8Ro4IIYkmm0yzVRIJPWaM9OtsUINQ1TOBHXfg==", null, false, null, 3, "2360a538-d5e6-478a-839c-26e56c7e58ec", false, "admin@ammarha.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "9f2b7d4a-3c81-4e6a-b1d9-7a4f5c2e8d10", "8e445865-a24d-4543-a6c6-9443d048cdb9" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "9f2b7d4a-3c81-4e6a-b1d9-7a4f5c2e8d10", "8e445865-a24d-4543-a6c6-9443d048cdb9" });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8e445865-a24d-4543-a6c6-9443d048cdb9");

            migrationBuilder.DropColumn(
                name: "AccountStatus",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Technicians",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
