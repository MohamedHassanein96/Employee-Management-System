using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Employee_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class dataSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDefault",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "019943cb-d39d-7c65-9ac5-def5ad6a4556", "019943cd-3ca9-753c-8a37-a1e31ce5e47e", false, false, "Admin", "ADMIN" },
                    { "019943d0-80fa-7c0c-9d03-f4cfff59fdf7", "019943d0-b16f-70bc-bb64-64942fc58ebd", true, false, "Member", "MEMBER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "01994399-5f19-7f2c-9149-855758cf230c", 0, "01994399-5f19-7f2c-9149-8558ec047c6a", "admin@employee-management.com", true, "Employee Management", "Admin", false, null, "ADMIN@EMPLOYEE-MANAGEMENT.COM", "ADMIN@EMPLOYEE-MANAGEMENT.COM", "AQAAAAIAAYagAAAAEOFTM/wG3TXrFzW3q3yRjsV6iMIrP8S2yt2FoMMIYLYF0eHXipglN1v1Zz5rfCDCng==", null, false, "12D76F8B04664F14A1ABCE22AB082B5F", false, "admin@employee-management.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "019943cb-d39d-7c65-9ac5-def5ad6a4556", "01994399-5f19-7f2c-9149-855758cf230c" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "019943d0-80fa-7c0c-9d03-f4cfff59fdf7");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "019943cb-d39d-7c65-9ac5-def5ad6a4556", "01994399-5f19-7f2c-9149-855758cf230c" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "019943cb-d39d-7c65-9ac5-def5ad6a4556");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01994399-5f19-7f2c-9149-855758cf230c");

            migrationBuilder.DropColumn(
                name: "IsDefault",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AspNetRoles");
        }
    }
}
