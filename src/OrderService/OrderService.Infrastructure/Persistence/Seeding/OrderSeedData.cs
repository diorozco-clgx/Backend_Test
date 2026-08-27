using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Persistence.Seeding;

internal static class OrderSeedData
{
    public static void ApplyOrderSeedData(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                CustomerId = "cust-001",
                Status = OrderStatus.Pending,
                TotalAmount = 79.98m,
                OrderDate = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 2,
                CustomerId = "cust-002",
                Status = OrderStatus.Confirmed,
                TotalAmount = 199.97m,
                OrderDate = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 3,
                CustomerId = "cust-003",
                Status = OrderStatus.Processing,
                TotalAmount = 419.96m,
                OrderDate = new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 4,
                CustomerId = "cust-004",
                Status = OrderStatus.Shipped,
                TotalAmount = 309.98m,
                OrderDate = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 5,
                CustomerId = "cust-005",
                Status = OrderStatus.Delivered,
                TotalAmount = 639.97m,
                OrderDate = new DateTime(2026, 1, 6, 0, 0, 0, DateTimeKind.Utc)
            });

        modelBuilder.Entity<OrderItem>().HasData(
            new
            {
                Id = 1,
                OrderId = 1,
                ProductId = 1,
                Quantity = 1,
                UnitPrice = 49.99m
            },
            new
            {
                Id = 2,
                OrderId = 1,
                ProductId = 2,
                Quantity = 1,
                UnitPrice = 29.99m
            },
            new
            {
                Id = 3,
                OrderId = 2,
                ProductId = 3,
                Quantity = 1,
                UnitPrice = 119.99m
            },
            new
            {
                Id = 4,
                OrderId = 2,
                ProductId = 9,
                Quantity = 2,
                UnitPrice = 39.99m
            },
            new
            {
                Id = 5,
                OrderId = 3,
                ProductId = 4,
                Quantity = 1,
                UnitPrice = 249.99m
            },
            new
            {
                Id = 6,
                OrderId = 3,
                ProductId = 10,
                Quantity = 1,
                UnitPrice = 49.99m
            },
            new
            {
                Id = 7,
                OrderId = 3,
                ProductId = 7,
                Quantity = 2,
                UnitPrice = 59.99m
            },
            new
            {
                Id = 8,
                OrderId = 4,
                ProductId = 6,
                Quantity = 1,
                UnitPrice = 179.99m
            },
            new
            {
                Id = 9,
                OrderId = 4,
                ProductId = 8,
                Quantity = 1,
                UnitPrice = 129.99m
            },
            new
            {
                Id = 10,
                OrderId = 5,
                ProductId = 12,
                Quantity = 1,
                UnitPrice = 399.99m
            },
            new
            {
                Id = 11,
                OrderId = 5,
                ProductId = 11,
                Quantity = 1,
                UnitPrice = 149.99m
            },
            new
            {
                Id = 12,
                OrderId = 5,
                ProductId = 5,
                Quantity = 1,
                UnitPrice = 89.99m
            });
    }
}
