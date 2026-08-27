using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

/*
 * WARNING: This migration was generated from EF Core HasData seed data and assumes a fresh/empty database.
 * HasData-based seed migrations are not safe to apply against databases that already contain live rows using
 * the same identity key range, because the generated INSERT statements target fixed primary key values.
 *
 * In a real production system, demo/seed data should be handled outside HasData with an idempotent approach,
 * such as a MERGE / IF NOT EXISTS script or conditional startup seeding that checks for existing rows first.
 */

namespace ProductService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExpandProductSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Full-size wired keyboard with quiet membrane switches, spill-resistant tray, and a numeric keypad for everyday office work.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Contoured wireless mouse with adjustable DPI, silent clicks, and textured side grips designed for long work sessions.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Eight-in-one USB-C dock with dual HDMI outputs, gigabit ethernet, SD card readers, and 100W passthrough charging.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "27-inch QHD IPS monitor with a 75Hz refresh rate, ultra-thin bezels, and height-adjustable stand for dual-screen desks.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Over-ear USB gaming headset with virtual 7.1 surround sound, flip-to-mute microphone, and breathable memory-foam earcups.");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "Price", "Stock", "UpdatedAt" },
                values: new object[,]
                {
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dual-band Wi-Fi 6 router with OFDMA support, four gigabit LAN ports, and parental controls for busy home offices.", "Wi-Fi 6 Router", 179.99m, 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Full HD webcam with autofocus, dual noise-reducing microphones, and a privacy shutter for remote meetings.", "1080p Webcam", 59.99m, 22, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Pocket-sized USB 3.2 solid-state drive delivering up to 1,050 MB/s transfers for project backups and media libraries.", "Portable SSD 1TB", 129.99m, 14, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Aluminum ventilated laptop stand with adjustable height and angle settings to improve posture at shared desks.", "Laptop Stand", 39.99m, 31, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Compact GaN wall charger with dual USB-C ports capable of fast-charging laptops, tablets, and phones from one outlet.", "USB-C Charger 65W", 49.99m, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "True wireless earbuds with active noise cancellation, transparency mode, and a 24-hour charging case.", "Noise-Cancelling Earbuds", 149.99m, 18, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ergonomic mesh office chair with adjustable lumbar support, 3D armrests, and a reclining synchro-tilt mechanism.", "Mesh Office Chair", 399.99m, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Sample catalog item for initial scaffolding.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Sample catalog item for initial scaffolding.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Sample catalog item for initial scaffolding.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Sample catalog item for initial scaffolding.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Sample catalog item for initial scaffolding.");
        }
    }
}
