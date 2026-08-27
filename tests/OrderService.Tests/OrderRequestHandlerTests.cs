using FluentAssertions;
using FluentValidation;
using Moq;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Contracts;
using OrderService.Application.Integrations;
using OrderService.Application.Orders.Commands;
using OrderService.Application.Orders.Queries;
using OrderService.Application.Validation;
using OrderService.Domain.Entities;

namespace OrderService.Tests;

public sealed class OrderRequestHandlerTests
{
    private readonly Mock<IOrderRepository> orderRepository = new();
    private readonly Mock<IProductServiceClient> productServiceClient = new();

    [Fact]
    public async Task GetOrdersQueryHandler_ReturnsMappedOrders()
    {
        orderRepository
            .Setup(repository => repository.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new Order
                {
                    Id = 1,
                    CustomerId = "customer-1",
                    Status = OrderStatus.Pending,
                    TotalAmount = 20m,
                    OrderDate = new DateTime(2026, 8, 26, 0, 0, 0, DateTimeKind.Utc),
                    Items = [new OrderItem { Id = 3, ProductId = 10, Quantity = 2, UnitPrice = 10m }]
                }
            ]);
        var handler = new GetOrdersQueryHandler(orderRepository.Object);

        var result = await handler.Handle(new GetOrdersQuery(), CancellationToken.None);

        result.Should().ContainSingle();
        result[0].CustomerId.Should().Be("customer-1");
        result[0].Items.Should().ContainSingle();
    }

    [Fact]
    public async Task GetOrderByIdQueryHandler_WhenOrderExists_ReturnsMappedOrder()
    {
        orderRepository
            .Setup(repository => repository.GetByIdAsync(50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Order
            {
                Id = 50,
                CustomerId = "customer-50",
                Status = OrderStatus.Confirmed,
                TotalAmount = 15m,
                OrderDate = new DateTime(2026, 8, 26, 0, 0, 0, DateTimeKind.Utc),
                Items = [new OrderItem { Id = 8, ProductId = 2, Quantity = 3, UnitPrice = 5m }]
            });
        var handler = new GetOrderByIdQueryHandler(orderRepository.Object);

        var result = await handler.Handle(new GetOrderByIdQuery(50), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(50);
        result.Status.Should().Be(OrderStatus.Confirmed);
        result.Items.Should().ContainSingle(item => item.ProductId == 2 && item.Quantity == 3);
    }

    [Fact]
    public async Task GetOrderByIdQueryHandler_WhenOrderMissing_ReturnsNull()
    {
        orderRepository
            .Setup(repository => repository.GetByIdAsync(404, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);
        var handler = new GetOrderByIdQueryHandler(orderRepository.Object);

        var result = await handler.Handle(new GetOrderByIdQuery(404), CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateOrderCommandHandler_WithValidRequest_PersistsOrderAndCalculatesTotal()
    {
        Order? savedOrder = null;
        productServiceClient
            .Setup(client => client.GetProductByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProductServiceProductDto(10, "Mouse", 999m, 10));
        productServiceClient
            .Setup(client => client.GetProductByIdAsync(11, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProductServiceProductDto(11, "Keyboard", 888m, 4));
        orderRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) =>
            {
                order.Id = 12;
                savedOrder = order;
            })
            .Returns(Task.CompletedTask);
        var handler = CreateCreateOrderHandler();
        var request = new CreateOrderRequest(
            " customer-1 ",
            [
                new CreateOrderItemRequest(10, 2, 5.50m),
                new CreateOrderItemRequest(11, 4, 1.25m)
            ]);

        var result = await handler.Handle(new CreateOrderCommand(request), CancellationToken.None);

        savedOrder.Should().NotBeNull();
        savedOrder!.CustomerId.Should().Be("customer-1");
        savedOrder.Status.Should().Be(OrderStatus.Pending);
        savedOrder.TotalAmount.Should().Be(16m);
        savedOrder.Items.Should().HaveCount(2);
        result.Id.Should().Be(12);
        result.TotalAmount.Should().Be(16m);
        result.Items.Should().HaveCount(2);
        orderRepository.Verify(repository => repository.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        orderRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateOrderCommandHandler_WhenProductMissing_ThrowsValidationException()
    {
        productServiceClient
            .Setup(client => client.GetProductByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductServiceProductDto?)null);
        var handler = CreateCreateOrderHandler();
        var request = new CreateOrderRequest("customer-1", [new CreateOrderItemRequest(10, 1, 10m)]);

        var act = () => handler.Handle(new CreateOrderCommand(request), CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ValidationException>();
        exception.Which.Errors.Should().Contain(error => error.PropertyName == "Items[0].ProductId");
        orderRepository.Verify(repository => repository.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateOrderCommandHandler_WhenRequestedQuantityExceedsStock_ThrowsValidationException()
    {
        productServiceClient
            .Setup(client => client.GetProductByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProductServiceProductDto(10, "Mouse", 10m, 1));
        var handler = CreateCreateOrderHandler();
        var request = new CreateOrderRequest("customer-1", [new CreateOrderItemRequest(10, 2, 10m)]);

        var act = () => handler.Handle(new CreateOrderCommand(request), CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ValidationException>();
        exception.Which.Errors.Should().Contain(error => error.PropertyName == "Items[0].Quantity");
        orderRepository.Verify(repository => repository.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        orderRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateOrderCommandHandler_WithInvalidRequest_ThrowsValidationExceptionBeforeCallingProductService()
    {
        var handler = CreateCreateOrderHandler();
        var request = new CreateOrderRequest("customer-1", []);

        var act = () => handler.Handle(new CreateOrderCommand(request), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        productServiceClient.Verify(client => client.GetProductByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        orderRepository.Verify(repository => repository.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateOrderStatusCommandHandler_WithValidTransition_UpdatesOrder()
    {
        var order = new Order
        {
            Id = 5,
            CustomerId = "customer-1",
            Status = OrderStatus.Pending,
            TotalAmount = 10m,
            OrderDate = DateTime.UtcNow,
            Items = [new OrderItem { Id = 1, ProductId = 9, Quantity = 1, UnitPrice = 10m }]
        };
        orderRepository
            .Setup(repository => repository.GetTrackedByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        var handler = CreateUpdateOrderStatusHandler();

        var result = await handler.Handle(new UpdateOrderStatusCommand(5, new UpdateOrderStatusRequest("Confirmed")), CancellationToken.None);

        order.Status.Should().Be(OrderStatus.Confirmed);
        result.Status.Should().Be(OrderStatus.Confirmed);
        orderRepository.Verify(repository => repository.Update(order), Times.Once);
        orderRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateOrderStatusCommandHandler_WithUnknownStatus_ThrowsValidationException()
    {
        var order = new Order
        {
            Id = 5,
            CustomerId = "customer-1",
            Status = OrderStatus.Pending,
            TotalAmount = 10m,
            OrderDate = DateTime.UtcNow
        };
        orderRepository
            .Setup(repository => repository.GetTrackedByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        var handler = CreateUpdateOrderStatusHandler();

        var act = () => handler.Handle(new UpdateOrderStatusCommand(5, new UpdateOrderStatusRequest("Nope")), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        orderRepository.Verify(repository => repository.Update(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task UpdateOrderStatusCommandHandler_WithInvalidTransition_ThrowsValidationException()
    {
        var order = new Order
        {
            Id = 5,
            CustomerId = "customer-1",
            Status = OrderStatus.Shipped,
            TotalAmount = 10m,
            OrderDate = DateTime.UtcNow
        };
        orderRepository
            .Setup(repository => repository.GetTrackedByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        var handler = CreateUpdateOrderStatusHandler();

        var act = () => handler.Handle(new UpdateOrderStatusCommand(5, new UpdateOrderStatusRequest("Pending")), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        orderRepository.Verify(repository => repository.Update(It.IsAny<Order>()), Times.Never);
        orderRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateOrderStatusCommandHandler_WhenOrderMissing_ThrowsKeyNotFoundException()
    {
        orderRepository
            .Setup(repository => repository.GetTrackedByIdAsync(404, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);
        var handler = CreateUpdateOrderStatusHandler();

        var act = () => handler.Handle(new UpdateOrderStatusCommand(404, new UpdateOrderStatusRequest("Confirmed")), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
        orderRepository.Verify(repository => repository.Update(It.IsAny<Order>()), Times.Never);
    }

    private CreateOrderCommandHandler CreateCreateOrderHandler() =>
        new(orderRepository.Object, productServiceClient.Object, new CreateOrderRequestValidator());

    private UpdateOrderStatusCommandHandler CreateUpdateOrderStatusHandler() =>
        new(orderRepository.Object, new UpdateOrderStatusRequestValidator());
}
