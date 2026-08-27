using MediatR;
using FluentValidation;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Contracts;
using OrderService.Application.Integrations;

namespace OrderService.Application.Orders.Commands;

public sealed record CreateOrderCommand(CreateOrderRequest Request) : IRequest<OrderDto>;

public sealed class CreateOrderCommandHandler(
    IOrderRepository orderRepository,
    IProductServiceClient productServiceClient,
    IValidator<CreateOrderRequest> createOrderValidator) : IRequestHandler<CreateOrderCommand, OrderDto>
{
    public Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken) =>
        OrderBusinessLogic.CreateAsync(
            orderRepository,
            productServiceClient,
            createOrderValidator,
            request.Request,
            cancellationToken);
}
