using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoServerApp.Migrations
{
    /// <inheritdoc />
    public partial class InitTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 19, 26, 58, 920, DateTimeKind.Local).AddTicks(2567));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 19, 26, 58, 920, DateTimeKind.Local).AddTicks(2605));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 19, 26, 58, 920, DateTimeKind.Local).AddTicks(2606));

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 15, 19, 26, 58, 920, DateTimeKind.Local).AddTicks(2607));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
