using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoServerApp.Migrations
{
    /// <inheritdoc />
    public partial class AddRest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Taskitems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Taskitems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 12, 46, 42, 997, DateTimeKind.Local).AddTicks(3341));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 12, 46, 42, 997, DateTimeKind.Local).AddTicks(3355));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 12, 46, 42, 997, DateTimeKind.Local).AddTicks(3357));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 12, 46, 42, 997, DateTimeKind.Local).AddTicks(3358));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Taskitems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Taskitems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 10, 48, 8, 775, DateTimeKind.Local).AddTicks(861));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 10, 48, 8, 775, DateTimeKind.Local).AddTicks(876));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 10, 48, 8, 775, DateTimeKind.Local).AddTicks(877));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 10, 48, 8, 775, DateTimeKind.Local).AddTicks(879));
        }
    }
}
