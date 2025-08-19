using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaApiComControllers.Migrations
{
    /// <inheritdoc />
    public partial class NewN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tarefas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Data",
                value: new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tarefas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Data",
                value: new DateTime(2025, 8, 15, 15, 41, 31, 995, DateTimeKind.Local).AddTicks(5535));
        }
    }
}
