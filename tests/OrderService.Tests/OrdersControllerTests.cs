using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using OrderService.Api.Controllers;
using OrderService.Api.Models;
using OrderService.Application.Contracts;
using OrderService.Application.Orders.Commands;
using OrderService.Application.Orders.Queries;
using OrderService.Domain.Entities;

namespace OrderService.Tests;

public sealed class OrdersControllerTests
{
    private readonly Mock<IMediator> mediator = new();

    [Fact]
    public async Task GetOrders_ReturnsOk()
    {
        var expected = new List<OrderDto> { CreateOrderDto(1) };
        mediator
            .Setup(service => service.Send(It.IsAny<GetOrdersQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var controller = CreateController();

        var result = await controller.GetOrders(CancellationToken.None);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(expected);
        mediator.Verify(
            service => service.Send(It.IsAny<GetOrdersQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetOrderById_WhenOrderExists_ReturnsOk()
    {
        var expected = CreateOrderDto(10);
        mediator
            .Setup(service => service.Send(It.Is<GetOrderByIdQuery>(query => query.Id == 10), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var controller = CreateController();

        var result = await controller.GetOrderById(10, CancellationToken.None);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(expected);
        mediator.Verify(
            service => service.Send(It.Is<GetOrderByIdQuery>(query => query.Id == 10), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetOrderById_WhenOrderMissing_ReturnsNotFound()
    {
        mediator
            .Setup(service => service.Send(It.Is<GetOrderByIdQuery>(query => query.Id == 99), It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderDto?)null);
        var controller = CreateController("order-corr-99");

        var result = await controller.GetOrderById(99, CancellationToken.None);

        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var response = notFoundResult.Value.Should().BeOfType<ApiErrorResponse>().Subject;
        response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        response.CorrelationId.Should().Be("order-corr-99");
        response.Message.Should().Be("Order 99 was not found.");
        response.Errors.Should().BeNull();
        mediator.Verify(
            service => service.Send(It.Is<GetOrderByIdQuery>(query => query.Id == 99), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateOrder_WithValidRequest_ReturnsCreatedAtAction()
    {
        var request = new CreateOrderRequest("customer-1", [new CreateOrderItemRequest(5, 2, 10m)]);
        var createdOrder = CreateOrderDto(7);
        mediator
            .Setup(service => service.Send(It.Is<CreateOrderCommand>(command => command.Request == request), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdOrder);
        var controller = CreateController();

        var result = await controller.CreateOrder(request, CancellationToken.None);

        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.ActionName.Should().Be(nameof(OrdersController.GetOrderById));
        createdResult.RouteValues.Should().ContainKey("id").WhoseValue.Should().Be(createdOrder.Id);
        createdResult.Value.Should().BeSameAs(createdOrder);
        mediator.Verify(
            service => service.Send(It.Is<CreateOrderCommand>(command => command.Request == request), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateOrder_WhenMediatorThrowsValidationException_PropagatesException()
    {
        var request = new CreateOrderRequest("customer-1", [new CreateOrderItemRequest(5, 20, 10m)]);
        mediator
            .Setup(service => service.Send(It.Is<CreateOrderCommand>(command => command.Request == request), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Validation failed."));
        var controller = CreateController();

        var act = () => controller.CreateOrder(request, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task UpdateOrderStatus_WithValidRequest_ReturnsOk()
    {
        var request = new UpdateOrderStatusRequest("Confirmed");
        var updatedOrder = CreateOrderDto(4, OrderStatus.Confirmed);
        mediator
            .Setup(service => service.Send(
                It.Is<UpdateOrderStatusCommand>(command => command.Id == 4 && command.Request == request),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedOrder);
        var controller = CreateController();

        var result = await controller.UpdateOrderStatus(4, request, CancellationToken.None);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(updatedOrder);
        mediator.Verify(
            service => service.Send(
                It.Is<UpdateOrderStatusCommand>(command => command.Id == 4 && command.Request == request),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateOrderStatus_WhenMediatorThrowsNotFound_PropagatesException()
    {
        var request = new UpdateOrderStatusRequest("Confirmed");
        mediator
            .Setup(service => service.Send(
                It.Is<UpdateOrderStatusCommand>(command => command.Id == 100 && command.Request == request),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("missing"));
        var controller = CreateController();

        var act = () => controller.UpdateOrderStatus(100, request, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task UpdateOrderStatus_WhenMediatorThrowsValidationException_PropagatesException()
    {
        var request = new UpdateOrderStatusRequest("Unknown");
        mediator
            .Setup(service => service.Send(
                It.Is<UpdateOrderStatusCommand>(command => command.Id == 4 && command.Request == request),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Validation failed."));
        var controller = CreateController();

        var act = () => controller.UpdateOrderStatus(4, request, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    private OrdersController CreateController(string? correlationId = null)
    {
        var controller = new OrdersController(mediator.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            controller.HttpContext.Request.Headers["X-Correlation-ID"] = correlationId;
        }

        return controller;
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
