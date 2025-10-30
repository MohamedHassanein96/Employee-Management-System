using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Employee_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class seedingHRandManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "019943cb-d39d-7c65-9ac5-def5ad6a4556",
                columns: new[] { "Name", "NormalizedName" },
                values: new object[] { "HR", "HR" });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[] { "023453cb-d39d-7c65-9ac5-def5ad6a4556", "019943cd-3bb9-853c-0a37-a1e31ce5e47e", false, false, "Manager", "MANAGER" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01994399-5f19-7f2c-9149-855758cf230c",
                columns: new[] { "Email", "FirstName", "LastName", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "Kareem@employee-management.com", "Kareem", "Taha", "KAREEM@EMPLOYEE-MANAGEMENT.COM", "KAREEM@EMPLOYEE-MANAGEMENT.COM", "Kareem@employee-management.com" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "IsDisabled", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "01994389-5f19-4f2c-9149-855758cf230c", 0, "05994399-5f19-7f2c-9100-8558ec047c6a", "Adel@employee-management.com", true, "Adel", false, "Ahmed", false, null, "ADEL@EMPLOYEE-MANAGEMENT.COM", "ADEL@EMPLOYEE-MANAGEMENT.COM", "AQAAAAIAAYagAAAAEOFTM/wG3TXrFzW3q3yRjsV6iMIrP8S2yt2FoMMIYLYF0eHXipglN1v1Zz5rfCDCng==", null, false, "12D75F8B04664F14A1ABCE22AC082B5F", false, "Adel@employee-management.com" },
                    { "01994389-5f19-7f2c-9149-855758cf230c", 0, "05994399-5f19-7f2c-9149-8558ec047c6a", "Mohamed@employee-management.com", true, "Mohamed", false, "Hassanein", false, null, "MOHAMED@EMPLOYEE-MANAGEMENT.COM", "MOHAMED@EMPLOYEE-MANAGEMENT.COM", "AQAAAAIAAYagAAAAEOFTM/wG3TXrFzW3q3yRjsV6iMIrP8S2yt2FoMMIYLYF0eHXipglN1v1Zz5rfCDCng==", null, false, "12D75F8B04664F14A1ABCE22AB082B5F", false, "Mohamed@employee-management.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "019943d0-80fa-7c0c-9d03-f4cfff59fdf7", "01994389-5f19-4f2c-9149-855758cf230c" },
                    { "023453cb-d39d-7c65-9ac5-def5ad6a4556", "01994389-5f19-7f2c-9149-855758cf230c" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Name",
                table: "Departments",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Departments_Name",
                table: "Departments");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "019943d0-80fa-7c0c-9d03-f4cfff59fdf7", "01994389-5f19-4f2c-9149-855758cf230c" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "023453cb-d39d-7c65-9ac5-def5ad6a4556", "01994389-5f19-7f2c-9149-855758cf230c" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "023453cb-d39d-7c65-9ac5-def5ad6a4556");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01994389-5f19-4f2c-9149-855758cf230c");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01994389-5f19-7f2c-9149-855758cf230c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "019943cb-d39d-7c65-9ac5-def5ad6a4556",
                columns: new[] { "Name", "NormalizedName" },
                values: new object[] { "Admin", "ADMIN" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01994399-5f19-7f2c-9149-855758cf230c",
                columns: new[] { "Email", "FirstName", "LastName", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "admin@employee-management.com", "Employee Management", "Admin", "ADMIN@EMPLOYEE-MANAGEMENT.COM", "ADMIN@EMPLOYEE-MANAGEMENT.COM", "admin@employee-management.com" });
        }
    }
}
