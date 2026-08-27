using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Persistence.Repositories;

namespace OrderService.Tests;

public sealed class OrderRepositoryTests
{
    [Fact]
    public async Task AddAsync_PersistsOrderWithItems()
    {
        await using var dbContext = CreateDbContext();
        var repository = new OrderRepository(dbContext);
        var order = CreateOrder(1, OrderStatus.Pending, 2);

        await repository.AddAsync(order, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var persisted = await dbContext.Orders.Include(item => item.Items).SingleAsync();
        persisted.CustomerId.Should().Be("customer-1");
        persisted.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOrderExists_ReturnsOrderWithItems()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Orders.Add(CreateOrder(5, OrderStatus.Pending, 2));
        await dbContext.SaveChangesAsync();
        var repository = new OrderRepository(dbContext);

        var result = await repository.GetByIdAsync(5, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOrderMissing_ReturnsNull()
    {
        await using var dbContext = CreateDbContext();
        var repository = new OrderRepository(dbContext);

        var result = await repository.GetByIdAsync(99, CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetTrackedByIdAsync_ReturnsTrackedOrderThatCanBeUpdated()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Orders.Add(CreateOrder(6, OrderStatus.Pending, 1));
        await dbContext.SaveChangesAsync();
        var repository = new OrderRepository(dbContext);

        var tracked = await repository.GetTrackedByIdAsync(6, CancellationToken.None);
        tracked.Should().NotBeNull();
        tracked!.Status = OrderStatus.Confirmed;
        repository.Update(tracked);
        await repository.SaveChangesAsync(CancellationToken.None);

        var persisted = await dbContext.Orders.AsNoTracking().SingleAsync(order => order.Id == 6);
        persisted.Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public async Task ListAsync_ReturnsOrdersOrderedByIdWithItems()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Orders.AddRange(
            CreateOrder(2, OrderStatus.Confirmed, 1),
            CreateOrder(1, OrderStatus.Pending, 2));
        await dbContext.SaveChangesAsync();
        var repository = new OrderRepository(dbContext);

        var result = await repository.ListAsync(CancellationToken.None);

        result.Select(order => order.Id).Should().Equal(1, 2);
        result[0].Items.Should().HaveCount(2);
        result[1].Items.Should().ContainSingle();
    }

    private static OrderDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new OrderDbContext(options);
    }

    private static Order CreateOrder(int id, OrderStatus status, int itemCount)
    {
        var items = Enumerable.Range(1, itemCount)
            .Select(index => new OrderItem
            {
                Id = (id * 10) + index,
                ProductId = 100 + index,
                Quantity = index,
                UnitPrice = 10m * index
            })
            .ToList();

        return new Order
        {
            Id = id,
            CustomerId = "customer-1",
            Status = status,
            TotalAmount = items.Sum(item => item.Quantity * item.UnitPrice),
            OrderDate = new DateTime(2026, 8, 26, 0, 0, 0, DateTimeKind.Utc),
            Items = items
        };
    }
}
