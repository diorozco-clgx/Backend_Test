using FluentAssertions;
using MediatR;
using Moq;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Contracts;
using OrderService.Application.Integrations;
using OrderService.Application.Orders.Commands;
using OrderService.Application.Orders.Queries;
using OrderService.Application.Services;
using OrderService.Application.Validation;
using OrderService.Domain.Entities;

namespace OrderService.Tests;

public sealed class OrderAppServiceTests
{
    private readonly Mock<IMediator> mediator = new();
    private readonly Mock<IOrderRepository> orderRepository = new();
    private readonly Mock<IProductServiceClient> productServiceClient = new();

    [Fact]
    public async Task ListAsync_WhenConstructedWithMediator_DelegatesToGetOrdersQuery()
    {
        var expected = new List<OrderDto> { CreateOrderDto(1) };
        mediator
            .Setup(service => service.Send(It.IsAny<GetOrdersQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var service = new OrderAppService(mediator.Object);

        var result = await service.ListAsync(CancellationToken.None);

        result.Should().BeSameAs(expected);
        mediator.Verify(
            dependency => dependency.Send(It.IsAny<GetOrdersQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenConstructedWithMediator_DelegatesToGetOrderByIdQuery()
    {
        var expected = CreateOrderDto(5);
        mediator
            .Setup(service => service.Send(It.Is<GetOrderByIdQuery>(query => query.Id == 5), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var service = new OrderAppService(mediator.Object);

        var result = await service.GetByIdAsync(5, CancellationToken.None);

        result.Should().BeSameAs(expected);
        mediator.Verify(
            dependency => dependency.Send(It.Is<GetOrderByIdQuery>(query => query.Id == 5), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenConstructedWithMediator_DelegatesToCreateOrderCommand()
    {
        var request = new CreateOrderRequest("customer-1", [new CreateOrderItemRequest(10, 2, 5.50m)]);
        var expected = CreateOrderDto(7);
        mediator
            .Setup(service => service.Send(It.Is<CreateOrderCommand>(command => command.Request == request), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var service = new OrderAppService(mediator.Object);

        var result = await service.CreateAsync(request, CancellationToken.None);

        result.Should().BeSameAs(expected);
        mediator.Verify(
            dependency => dependency.Send(It.Is<CreateOrderCommand>(command => command.Request == request), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenConstructedWithMediator_DelegatesToUpdateOrderStatusCommand()
    {
        var request = new UpdateOrderStatusRequest("Confirmed");
        var expected = CreateOrderDto(7, OrderStatus.Confirmed);
        mediator
            .Setup(service => service.Send(
                It.Is<UpdateOrderStatusCommand>(command => command.Id == 7 && command.Request == request),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var service = new OrderAppService(mediator.Object);

        var result = await service.UpdateStatusAsync(7, request, CancellationToken.None);

        result.Should().BeSameAs(expected);
        mediator.Verify(
            dependency => dependency.Send(
                It.Is<UpdateOrderStatusCommand>(command => command.Id == 7 && command.Request == request),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenConstructedWithDependencies_UsesCompatibilityFallback()
    {
        Order? savedOrder = null;
        productServiceClient
            .Setup(client => client.GetProductByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProductServiceProductDto(10, "Mouse", 999m, 10));
        orderRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) =>
            {
                order.Id = 12;
                savedOrder = order;
            })
            .Returns(Task.CompletedTask);
        var service = new OrderAppService(
            orderRepository.Object,
            productServiceClient.Object,
            new CreateOrderRequestValidator(),
            new UpdateOrderStatusRequestValidator());
        var request = new CreateOrderRequest(
            " customer-1 ",
            [new CreateOrderItemRequest(10, 2, 5.50m)]);

        var result = await service.CreateAsync(request, CancellationToken.None);

        savedOrder.Should().NotBeNull();
        savedOrder!.CustomerId.Should().Be("customer-1");
        result.Id.Should().Be(12);
        result.TotalAmount.Should().Be(11m);
        orderRepository.Verify(repository => repository.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        orderRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static OrderDto CreateOrderDto(int id, OrderStatus status = OrderStatus.Pending) =>
        new(
            id,
            "customer-1",
            status,
            20m,
            new DateTime(2026, 8, 26, 0, 0, 0, DateTimeKind.Utc),
            [new OrderItemDto(1, 5, 2, 10m)]);
}
