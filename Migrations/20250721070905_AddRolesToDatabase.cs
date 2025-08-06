using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductApi.Migrations
{
    /// <inheritdoc />
    public partial class AddRolesToDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "155700f3-39f1-49c8-8be4-a460b1fae5d0");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "366ff420-fc17-4452-9433-17311e205d05");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3c383be6-e7c0-467a-82aa-e85d34ad10fa");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "444d321f-56bb-47d7-8f2a-9bb119dc0ced");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9d47f893-093a-432c-8765-d97e6ae57277");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ce27b2d0-3839-4d17-98ce-4d8468e326eb");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "4804200a-84ba-4d43-b1cb-cc3c0bb1e141", null, "User", "USER" },
                    { "8d25f1fd-1768-4397-9aa5-0e91cabd6a51", null, "Admin", "ADMIN" },
                    { "b3592f06-c6d1-47b8-9886-bacfb0f7deb3", null, "Editor", "EDITOR" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4804200a-84ba-4d43-b1cb-cc3c0bb1e141");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8d25f1fd-1768-4397-9aa5-0e91cabd6a51");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b3592f06-c6d1-47b8-9886-bacfb0f7deb3");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "155700f3-39f1-49c8-8be4-a460b1fae5d0", null, "Admin", "ADMIN" },
                    { "366ff420-fc17-4452-9433-17311e205d05", null, "Admin", "ADMIN" },
                    { "3c383be6-e7c0-467a-82aa-e85d34ad10fa", null, "User", "USER" },
                    { "444d321f-56bb-47d7-8f2a-9bb119dc0ced", null, "User", "USER" },
                    { "9d47f893-093a-432c-8765-d97e6ae57277", null, "Editor", "EDITOR" },
                    { "ce27b2d0-3839-4d17-98ce-4d8468e326eb", null, "Editor", "EDITOR" }
                });
        }
    }
}
