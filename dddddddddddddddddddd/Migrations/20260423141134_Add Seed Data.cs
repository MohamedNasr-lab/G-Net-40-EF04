using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dddddddddddddddddddd.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[] { 1, "a@a.com", "Ahmed", new DateTime(2020, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01000000000" });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Id", "Address", "Code", "ManagerId", "Name", "PhoneNumber" },
                values: new object[] { 1, "Nasr City", 100, 1, "Cairo", "022222" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
