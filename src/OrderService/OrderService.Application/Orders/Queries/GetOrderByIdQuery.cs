using MediatR;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Contracts;

namespace OrderService.Application.Orders.Queries;

public sealed record GetOrderByIdQuery(int Id) : IRequest<OrderDto?>;

public sealed class GetOrderByIdQueryHandler(IOrderRepository orderRepository) : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    public Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken) =>
        OrderBusinessLogic.GetByIdAsync(orderRepository, request.Id, cancellationToken);
}
