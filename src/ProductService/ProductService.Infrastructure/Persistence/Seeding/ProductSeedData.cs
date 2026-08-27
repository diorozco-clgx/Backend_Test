using Microsoft.EntityFrameworkCore;
using ProductService.Domain.Entities;

namespace ProductService.Infrastructure.Persistence.Seeding;

internal static class ProductSeedData
{
    public static void ApplyProductSeedData(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Starter Keyboard",
                Description = "Full-size wired keyboard with quiet membrane switches, spill-resistant tray, and a numeric keypad for everyday office work.",
                Price = 49.99m,
                Stock = 25,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 2,
                Name = "Ergonomic Mouse",
                Description = "Contoured wireless mouse with adjustable DPI, silent clicks, and textured side grips designed for long work sessions.",
                Price = 29.99m,
                Stock = 40,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 3,
                Name = "USB-C Dock",
                Description = "Eight-in-one USB-C dock with dual HDMI outputs, gigabit ethernet, SD card readers, and 100W passthrough charging.",
                Price = 119.99m,
                Stock = 12,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 4,
                Name = "27-inch Monitor",
                Description = "27-inch QHD IPS monitor with a 75Hz refresh rate, ultra-thin bezels, and height-adjustable stand for dual-screen desks.",
                Price = 249.99m,
                Stock = 8,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 5,
                Name = "Mechanical Headset",
                Description = "Over-ear USB gaming headset with virtual 7.1 surround sound, flip-to-mute microphone, and breathable memory-foam earcups.",
                Price = 89.99m,
                Stock = 16,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 6,
                Name = "Wi-Fi 6 Router",
                Description = "Dual-band Wi-Fi 6 router with OFDMA support, four gigabit LAN ports, and parental controls for busy home offices.",
                Price = 179.99m,
                Stock = 9,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 7,
                Name = "1080p Webcam",
                Description = "Full HD webcam with autofocus, dual noise-reducing microphones, and a privacy shutter for remote meetings.",
                Price = 59.99m,
                Stock = 22,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 8,
                Name = "Portable SSD 1TB",
                Description = "Pocket-sized USB 3.2 solid-state drive delivering up to 1,050 MB/s transfers for project backups and media libraries.",
                Price = 129.99m,
                Stock = 14,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 9,
                Name = "Laptop Stand",
                Description = "Aluminum ventilated laptop stand with adjustable height and angle settings to improve posture at shared desks.",
                Price = 39.99m,
                Stock = 31,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 10,
                Name = "USB-C Charger 65W",
                Description = "Compact GaN wall charger with dual USB-C ports capable of fast-charging laptops, tablets, and phones from one outlet.",
                Price = 49.99m,
                Stock = 2,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 11,
                Name = "Noise-Cancelling Earbuds",
                Description = "True wireless earbuds with active noise cancellation, transparency mode, and a 24-hour charging case.",
                Price = 149.99m,
                Stock = 18,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 12,
                Name = "Mesh Office Chair",
                Description = "Ergonomic mesh office chair with adjustable lumbar support, 3D armrests, and a reclining synchro-tilt mechanism.",
                Price = 399.99m,
                Stock = 6,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}
