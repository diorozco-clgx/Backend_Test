using FluentAssertions;
using FluentValidation;
using OrderService.Application.Validation;
using OrderService.Domain.Entities;

namespace OrderService.Tests;

public sealed class OrderValidatorTests
{
    private readonly OrderValidator validator = new();

    [Fact]
    public async Task ValidateAsync_WithValidOrder_Succeeds()
    {
        var order = new Order
        {
            CustomerId = "customer-1",
            TotalAmount = 10m,
            Items = [new OrderItem { ProductId = 5, Quantity = 1, UnitPrice = 10m }]
        };

        var result = await validator.ValidateAsync(order);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task ValidateAsync_WithInvalidOrder_ReturnsExpectedErrors()
    {
        var order = new Order
        {
            CustomerId = string.Empty,
            TotalAmount = 0m,
            Items = [new OrderItem { ProductId = 0, Quantity = 0, UnitPrice = 0m }]
        };

        var result = await validator.ValidateAsync(order);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(Order.CustomerId));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(Order.TotalAmount));
        result.Errors.Should().Contain(error => error.PropertyName == "Items[0].ProductId");
        result.Errors.Should().Contain(error => error.PropertyName == "Items[0].Quantity");
        result.Errors.Should().Contain(error => error.PropertyName == "Items[0].UnitPrice");
    }
}
