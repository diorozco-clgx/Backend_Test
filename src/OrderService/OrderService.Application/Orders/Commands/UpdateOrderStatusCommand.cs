using FluentValidation;
using MediatR;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Contracts;

namespace OrderService.Application.Orders.Commands;

public sealed record UpdateOrderStatusCommand(int Id, UpdateOrderStatusRequest Request) : IRequest<OrderDto>;

public sealed class UpdateOrderStatusCommandHandler(
    IOrderRepository orderRepository,
    IValidator<UpdateOrderStatusRequest> updateOrderStatusValidator) : IRequestHandler<UpdateOrderStatusCommand, OrderDto>
{
    public Task<OrderDto> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken) =>
        OrderBusinessLogic.UpdateStatusAsync(
            orderRepository,
            updateOrderStatusValidator,
            request.Id,
            request.Request,
            cancellationToken);
}
