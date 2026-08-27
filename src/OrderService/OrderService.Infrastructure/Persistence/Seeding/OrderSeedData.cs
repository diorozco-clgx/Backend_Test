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
                CustomerId = "seed-customer",
                Status = OrderStatus.Pending,
                TotalAmount = 79.98m,
                OrderDate = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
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
            });
    }
}
