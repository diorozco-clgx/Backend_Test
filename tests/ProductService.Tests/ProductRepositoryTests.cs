using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductService.Domain.Entities;
using ProductService.Infrastructure.Persistence;
using ProductService.Infrastructure.Persistence.Repositories;

namespace ProductService.Tests;

public sealed class ProductRepositoryTests
{
    [Fact]
    public async Task AddAsync_PersistsProduct()
    {
        await using var dbContext = CreateDbContext();
        var repository = new ProductRepository(dbContext);
        var product = CreateProduct(1, "Mouse");

        await repository.AddAsync(product, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var persisted = await dbContext.Products.SingleAsync();
        persisted.Name.Should().Be("Mouse");
        persisted.Price.Should().Be(19.99m);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsProduct()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Products.Add(CreateProduct(9, "Monitor"));
        await dbContext.SaveChangesAsync();
        var repository = new ProductRepository(dbContext);

        var result = await repository.GetByIdAsync(9, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Monitor");
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductMissing_ReturnsNull()
    {
        await using var dbContext = CreateDbContext();
        var repository = new ProductRepository(dbContext);

        var result = await repository.GetByIdAsync(123, CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_PersistsModifiedValues()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Products.Add(CreateProduct(3, "Old Name"));
        await dbContext.SaveChangesAsync();
        var repository = new ProductRepository(dbContext);
        var product = await dbContext.Products.SingleAsync(item => item.Id == 3);
        product.Name = "New Name";
        product.Price = 49.99m;
        product.Stock = 11;

        await repository.UpdateAsync(product, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var persisted = await dbContext.Products.AsNoTracking().SingleAsync(item => item.Id == 3);
        persisted.Name.Should().Be("New Name");
        persisted.Price.Should().Be(49.99m);
        persisted.Stock.Should().Be(11);
    }

    [Fact]
    public async Task DeleteAsync_RemovesProduct()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Products.Add(CreateProduct(4, "Keyboard"));
        await dbContext.SaveChangesAsync();
        var repository = new ProductRepository(dbContext);
        var product = await dbContext.Products.SingleAsync();

        await repository.DeleteAsync(product, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        dbContext.Products.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsOrderedItemsAndTotalCount()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Products.AddRange(
            CreateProduct(3, "Third"),
            CreateProduct(1, "First"),
            CreateProduct(2, "Second"));
        await dbContext.SaveChangesAsync();
        var repository = new ProductRepository(dbContext);

        var result = await repository.GetPagedAsync(2, 1, CancellationToken.None);

        result.TotalCount.Should().Be(3);
        result.Items.Should().ContainSingle();
        result.Items[0].Id.Should().Be(2);
    }

    [Fact]
    public async Task GetPagedAsync_WithOutOfRangePage_ReturnsEmptyItems()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Products.AddRange(CreateProduct(1, "First"), CreateProduct(2, "Second"));
        await dbContext.SaveChangesAsync();
        var repository = new ProductRepository(dbContext);

        var result = await repository.GetPagedAsync(5, 2, CancellationToken.None);

        result.TotalCount.Should().Be(2);
        result.Items.Should().BeEmpty();
    }

    private static ProductDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ProductDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ProductDbContext(options);
    }

    private static Product CreateProduct(int id, string name) =>
        new()
        {
            Id = id,
            Name = name,
            Description = $"{name} description",
            Price = 19.99m,
            Stock = 5,
            CreatedAt = new DateTime(2026, 8, 26, 0, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 8, 26, 0, 0, 0, DateTimeKind.Utc)
        };
}
