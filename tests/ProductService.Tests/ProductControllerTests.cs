using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProductService.Api.Controllers;
using ProductService.Application.Abstractions.Services;
using ProductService.Application.Models;

namespace ProductService.Tests;

public sealed class ProductControllerTests
{
    private readonly Mock<IProductAppService> productAppService = new();

    [Fact]
    public async Task GetProducts_WithValidPagination_ReturnsOk()
    {
        var expected = new PagedResult<ProductDto>(1, [CreateProductDto()]);
        productAppService
            .Setup(service => service.GetProductsAsync(2, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var controller = CreateController();

        var result = await controller.GetProducts(2, 5, CancellationToken.None);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(expected);
    }

    [Fact]
    public async Task GetProducts_WhenServiceThrowsValidationException_PropagatesException()
    {
        productAppService
            .Setup(service => service.GetProductsAsync(0, 5, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Validation failed."));
        var controller = CreateController();

        var act = () => controller.GetProducts(0, 5, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task GetProduct_WhenProductExists_ReturnsOk()
    {
        var expected = CreateProductDto();
        productAppService
            .Setup(service => service.GetByIdAsync(expected.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var controller = CreateController();

        var result = await controller.GetProduct(expected.Id, CancellationToken.None);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(expected);
    }

    [Fact]
    public async Task GetProduct_WhenServiceThrowsNotFound_PropagatesException()
    {
        productAppService
            .Setup(service => service.GetByIdAsync(42, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("missing"));
        var controller = CreateController();

        var act = () => controller.GetProduct(42, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task CreateProduct_WithValidRequest_ReturnsCreatedAtAction()
    {
        var request = new CreateProductRequest("Keyboard", "Mechanical", 199.99m, 4);
        var createdProduct = CreateProductDto(7);
        productAppService
            .Setup(service => service.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdProduct);
        var controller = CreateController();

        var result = await controller.CreateProduct(request, CancellationToken.None);

        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.ActionName.Should().Be(nameof(ProductsController.GetProduct));
        createdResult.RouteValues.Should().ContainKey("id").WhoseValue.Should().Be(createdProduct.Id);
        createdResult.Value.Should().BeSameAs(createdProduct);
    }

    [Fact]
    public async Task CreateProduct_WhenServiceThrowsValidationException_PropagatesException()
    {
        var request = new CreateProductRequest(" ", "Desc", 10m, 1);
        productAppService
            .Setup(service => service.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Validation failed."));
        var controller = CreateController();

        var act = () => controller.CreateProduct(request, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task UpdateProduct_WithValidRequest_ReturnsOk()
    {
        var request = new UpdateProductRequest("Monitor", "4K", 299.99m, 8);
        var updatedProduct = CreateProductDto(5, "Monitor", "4K", 299.99m, 8);
        productAppService
            .Setup(service => service.UpdateAsync(5, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedProduct);
        var controller = CreateController();

        var result = await controller.UpdateProduct(5, request, CancellationToken.None);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(updatedProduct);
    }

    [Fact]
    public async Task UpdateProduct_WhenServiceThrowsValidationException_PropagatesException()
    {
        var request = new UpdateProductRequest("Monitor", "4K", 0m, 8);
        productAppService
            .Setup(service => service.UpdateAsync(5, request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Validation failed."));
        var controller = CreateController();

        var act = () => controller.UpdateProduct(5, request, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task DeleteProduct_WhenProductExists_ReturnsNoContent()
    {
        var controller = CreateController();

        var result = await controller.DeleteProduct(5, CancellationToken.None);

        result.Should().BeOfType<NoContentResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        productAppService.Verify(service => service.DeleteAsync(5, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteProduct_WhenServiceThrowsNotFound_PropagatesException()
    {
        productAppService
            .Setup(service => service.DeleteAsync(99, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("missing"));
        var controller = CreateController();

        var act = () => controller.DeleteProduct(99, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    private ProductsController CreateController() => new(productAppService.Object);

    private static ProductDto CreateProductDto(
        int id = 1,
        string name = "Mouse",
        string description = "Wireless",
        decimal price = 25.50m,
        int stock = 3) =>
        new(
            id,
            name,
            description,
            price,
            stock,
            new DateTime(2026, 8, 26, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 8, 26, 0, 0, 0, DateTimeKind.Utc));
}
