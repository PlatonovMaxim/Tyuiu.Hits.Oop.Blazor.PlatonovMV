using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoServerApp.Migrations
{
    /// <inheritdoc />
    public partial class FinalWarehouseApp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "Taskitems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PaymentLog",
                table: "Taskitems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentType",
                table: "Taskitems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Taskitems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Taskitems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Description", "IsPaid", "PaymentLog", "PaymentType", "Price", "Quantity", "Title" },
                values: new object[] { new DateTime(2026, 12, 15, 19, 48, 38, 319, DateTimeKind.Local).AddTicks(8367), "Арт. NB-104 | Склад №1", false, null, "Банковская карта", 54000m, 1, "Ноутбук ASUS VivoBook" });

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "Description", "IsPaid", "PaymentLog", "PaymentType", "Price", "Quantity", "Title" },
                values: new object[] { new DateTime(2026, 12, 15, 19, 48, 38, 319, DateTimeKind.Local).AddTicks(8380), "Арт. MS-202 | Склад №1", false, null, "СБП (Система быстрых платежей)", 2500m, 2, "Беспроводная мышь Logitech" });

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "Description", "IsPaid", "PaymentLog", "PaymentType", "Price", "Quantity", "Title" },
                values: new object[] { new DateTime(2026, 12, 15, 19, 48, 38, 319, DateTimeKind.Local).AddTicks(8381), "Арт. PP-015 | Склад №2", false, null, "Банковский перевод", 450m, 1, "Офисная бумага А4 (упаковка)" });

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "Description", "IsPaid", "PaymentLog", "PaymentType", "Price", "Quantity", "Title" },
                values: new object[] { new DateTime(2026, 12, 15, 19, 48, 38, 319, DateTimeKind.Local).AddTicks(8382), "Арт. KB-88 | Склад №1", false, null, "Наличные на кассе", 6200m, 1, "Клавиатура механическая" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "Taskitems");

            migrationBuilder.DropColumn(
                name: "PaymentLog",
                table: "Taskitems");

            migrationBuilder.DropColumn(
                name: "PaymentType",
                table: "Taskitems");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Taskitems");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Taskitems");

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Description", "Title" },
                values: new object[] { new DateTime(2026, 12, 15, 19, 26, 58, 920, DateTimeKind.Local).AddTicks(2567), "Описание задачи 1", "Задача 1" });

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "Description", "Title" },
                values: new object[] { new DateTime(2026, 12, 15, 19, 26, 58, 920, DateTimeKind.Local).AddTicks(2605), "Описание задачи 2", "Задача 2" });

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "Description", "Title" },
                values: new object[] { new DateTime(2026, 12, 15, 19, 26, 58, 920, DateTimeKind.Local).AddTicks(2606), "Описание задачи 3", "Задача 3" });

            migrationBuilder.UpdateData(
                table: "Taskitems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "Description", "Title" },
                values: new object[] { new DateTime(2026, 12, 15, 19, 26, 58, 920, DateTimeKind.Local).AddTicks(2607), "Описание задачи 4", "Задача 4" });
        }
    }
}
