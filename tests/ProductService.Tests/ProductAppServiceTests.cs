using FluentAssertions;
using FluentValidation;
using Moq;
using ProductService.Application.Abstractions.Persistence;
using ProductService.Application.Models;
using ProductService.Application.Services;
using ProductService.Application.Validation;
using ProductService.Domain.Entities;

namespace ProductService.Tests;

public sealed class ProductAppServiceTests
{
    private readonly Mock<IProductRepository> productRepository = new();

    [Fact]
    public async Task GetProductsAsync_WithValidPagination_ReturnsMappedPagedResult()
    {
        var products = new PagedResult<Product>(
            3,
            [
                new Product { Id = 1, Name = "Mouse", Description = "Wireless", Price = 20m, Stock = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Product { Id = 2, Name = "Keyboard", Description = "Mechanical", Price = 80m, Stock = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            ]);
        productRepository
            .Setup(repository => repository.GetPagedAsync(2, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);
        var service = CreateService();

        var result = await service.GetProductsAsync(2, 2, CancellationToken.None);

        result.TotalCount.Should().Be(3);
        result.Items.Should().HaveCount(2);
        result.Items.Select(item => item.Id).Should().Equal(1, 2);
        productRepository.Verify(repository => repository.GetPagedAsync(2, 2, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetProductsAsync_WithInvalidPagination_ThrowsValidationException()
    {
        var service = CreateService();

        var act = () => service.GetProductsAsync(0, 10, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        productRepository.Verify(repository => repository.GetPagedAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsMappedProduct()
    {
        var product = new Product
        {
            Id = 8,
            Name = "Monitor",
            Description = "4K",
            Price = 399.99m,
            Stock = 9,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow
        };
        productRepository
            .Setup(repository => repository.GetByIdAsync(8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        var service = CreateService();

        var result = await service.GetByIdAsync(8, CancellationToken.None);

        result.Id.Should().Be(8);
        result.Name.Should().Be("Monitor");
        result.Price.Should().Be(399.99m);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ThrowsArgumentException()
    {
        var service = CreateService();

        var act = () => service.GetByIdAsync(0, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
        productRepository.Verify(repository => repository.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductMissing_ThrowsKeyNotFoundException()
    {
        productRepository
            .Setup(repository => repository.GetByIdAsync(41, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);
        var service = CreateService();

        var act = () => service.GetByIdAsync(41, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_PersistsTrimmedProduct()
    {
        Product? savedProduct = null;
        productRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Callback<Product, CancellationToken>((product, _) =>
            {
                product.Id = 17;
                savedProduct = product;
            })
            .Returns(Task.CompletedTask);
        var service = CreateService();
        var request = new CreateProductRequest("  Keyboard  ", "  Mechanical  ", 120.25m, 6);

        var result = await service.CreateAsync(request, CancellationToken.None);

        savedProduct.Should().NotBeNull();
        savedProduct!.Name.Should().Be("Keyboard");
        savedProduct.Description.Should().Be("Mechanical");
        savedProduct.Price.Should().Be(120.25m);
        savedProduct.Stock.Should().Be(6);
        result.Id.Should().Be(17);
        result.Name.Should().Be("Keyboard");
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.UpdatedAt.Should().Be(result.CreatedAt);
        productRepository.Verify(repository => repository.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        productRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidProduct_ThrowsValidationException()
    {
        var service = CreateService();
        var request = new CreateProductRequest(" ", "Bad", 0m, -1);

        var act = () => service.CreateAsync(request, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        productRepository.Verify(repository => repository.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
        productRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_UpdatesProductAndPersists()
    {
        var existingProduct = new Product
        {
            Id = 5,
            Name = "Old",
            Description = "Old description",
            Price = 10m,
            Stock = 1,
            CreatedAt = DateTime.UtcNow.AddDays(-7),
            UpdatedAt = DateTime.UtcNow.AddDays(-2)
        };
        productRepository
            .Setup(repository => repository.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingProduct);
        var service = CreateService();
        var request = new UpdateProductRequest("  New Name ", " New Description ", 15.75m, 11);

        var result = await service.UpdateAsync(5, request, CancellationToken.None);

        existingProduct.Name.Should().Be("New Name");
        existingProduct.Description.Should().Be("New Description");
        existingProduct.Price.Should().Be(15.75m);
        existingProduct.Stock.Should().Be(11);
        result.Name.Should().Be("New Name");
        result.Description.Should().Be("New Description");
        productRepository.Verify(repository => repository.UpdateAsync(existingProduct, It.IsAny<CancellationToken>()), Times.Once);
        productRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductMissing_ThrowsKeyNotFoundException()
    {
        productRepository
            .Setup(repository => repository.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);
        var service = CreateService();

        var act = () => service.UpdateAsync(99, new UpdateProductRequest("Name", "Desc", 15m, 2), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
        productRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidProduct_ThrowsValidationException()
    {
        var product = new Product
        {
            Id = 5,
            Name = "Name",
            Description = "Desc",
            Price = 10m,
            Stock = 4,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow.AddHours(-1)
        };
        productRepository
            .Setup(repository => repository.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        var service = CreateService();

        var act = () => service.UpdateAsync(5, new UpdateProductRequest(" ", "Desc", -5m, -1), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        productRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
        productRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_DeletesAndPersists()
    {
        var product = new Product { Id = 6, Name = "Mouse", Price = 9.99m, Stock = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        productRepository
            .Setup(repository => repository.GetByIdAsync(6, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        var service = CreateService();

        await service.DeleteAsync(6, CancellationToken.None);

        productRepository.Verify(repository => repository.DeleteAsync(product, It.IsAny<CancellationToken>()), Times.Once);
        productRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductMissing_ThrowsKeyNotFoundException()
    {
        productRepository
            .Setup(repository => repository.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);
        var service = CreateService();

        var act = () => service.DeleteAsync(7, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
        productRepository.Verify(repository => repository.DeleteAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
        productRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private ProductAppService CreateService() =>
        new(productRepository.Object, new ProductValidator(), new GetProductsQueryValidator());
}
