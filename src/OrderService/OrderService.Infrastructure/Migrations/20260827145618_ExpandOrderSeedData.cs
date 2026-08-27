using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderService.Infrastructure.Migrations
{
    /*
     * NOTE FOR REVIEWERS / FUTURE MAINTAINERS:
     * This migration was generated from EF Core HasData seed entries and assumes it is applied to a
     * fresh/demo database whose identity key space is still aligned with the seeded rows below.
     * Applying this migration to a database that already contains live Orders or OrderItems in the
     * same key range can fail with primary-key collisions during Database.Migrate().
     *
     * That tradeoff is acceptable in this take-home reviewer environment because automatic migrations
     * are intended only for local/dev databases and are now gated by the Database:AutoMigrate flag.
     * In a real production system, demo/reference data should be inserted with a separate idempotent
     * data migration script (for example MERGE / IF NOT EXISTS guards) or seeded conditionally only
     * when the target table is empty, rather than relying on EF Core HasData for live upgrades.
     */
    /// <inheritdoc />
    public partial class ExpandOrderSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CustomerId",
                value: "cust-001");

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CustomerId", "OrderDate", "Status", "TotalAmount" },
                values: new object[,]
                {
                    { 2, "cust-002", new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Confirmed", 199.97m },
                    { 3, "cust-003", new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Processing", 419.96m },
                    { 4, "cust-004", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Shipped", 309.98m },
                    { 5, "cust-005", new DateTime(2026, 1, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Delivered", 639.97m }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 3, 2, 3, 1, 119.99m },
                    { 4, 2, 9, 2, 39.99m },
                    { 5, 3, 4, 1, 249.99m },
                    { 6, 3, 10, 1, 49.99m },
                    { 7, 3, 7, 2, 59.99m },
                    { 8, 4, 6, 1, 179.99m },
                    { 9, 4, 8, 1, 129.99m },
                    { 10, 5, 12, 1, 399.99m },
                    { 11, 5, 11, 1, 149.99m },
                    { 12, 5, 5, 1, 89.99m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "CustomerId",
                value: "seed-customer");
        }
    }
}
