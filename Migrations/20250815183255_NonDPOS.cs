using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaApiComControllers.Migrations
{
    /// <inheritdoc />
    public partial class NonDPOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Statusfinal",
                table: "Tarefas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "Tarefas",
                columns: new[] { "Id", "Data", "Descrição", "Finalizada", "Nome", "Statusfinal" },
                values: new object[] { 1, new DateTime(2025, 8, 15, 15, 32, 54, 372, DateTimeKind.Local).AddTicks(958), "SEM DESCRIÇÃO", false, "FAZER FAXINA", 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tarefas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AlterColumn<string>(
                name: "Statusfinal",
                table: "Tarefas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
