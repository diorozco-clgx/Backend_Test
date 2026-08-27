using MediatR;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Contracts;

namespace OrderService.Application.Orders.Queries;

public sealed record GetOrdersQuery() : IRequest<IReadOnlyList<OrderDto>>;

public sealed class GetOrdersQueryHandler(IOrderRepository orderRepository) : IRequestHandler<GetOrdersQuery, IReadOnlyList<OrderDto>>
{
    public Task<IReadOnlyList<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken) =>
        OrderBusinessLogic.ListAsync(orderRepository, cancellationToken);
}
