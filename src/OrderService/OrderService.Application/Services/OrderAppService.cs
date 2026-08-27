using FluentValidation;
using MediatR;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Contracts;
using OrderService.Application.Integrations;
using OrderService.Application.Orders;
using OrderService.Application.Orders.Commands;
using OrderService.Application.Orders.Queries;

namespace OrderService.Application.Services;

public sealed class OrderAppService : IOrderAppService
{
    private readonly IMediator? mediator;
    private readonly IOrderRepository? orderRepository;
    private readonly IProductServiceClient? productServiceClient;
    private readonly IValidator<CreateOrderRequest>? createOrderValidator;
    private readonly IValidator<UpdateOrderStatusRequest>? updateOrderStatusValidator;

    public OrderAppService(IMediator mediator)
    {
        this.mediator = mediator;
    }

    public OrderAppService(
        IOrderRepository orderRepository,
        IProductServiceClient productServiceClient,
        IValidator<CreateOrderRequest> createOrderValidator,
        IValidator<UpdateOrderStatusRequest> updateOrderStatusValidator)
    {
        this.orderRepository = orderRepository;
        this.productServiceClient = productServiceClient;
        this.createOrderValidator = createOrderValidator;
        this.updateOrderStatusValidator = updateOrderStatusValidator;
    }

    public async Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        if (mediator is not null)
        {
            return await mediator.Send(new GetOrdersQuery(), cancellationToken);
        }

        return await OrderBusinessLogic.ListAsync(orderRepository!, cancellationToken);
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (mediator is not null)
        {
            return await mediator.Send(new GetOrderByIdQuery(id), cancellationToken);
        }

        return await OrderBusinessLogic.GetByIdAsync(orderRepository!, id, cancellationToken);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (mediator is not null)
        {
            return await mediator.Send(new CreateOrderCommand(request), cancellationToken);
        }

        return await OrderBusinessLogic.CreateAsync(
            orderRepository!,
            productServiceClient!,
            createOrderValidator!,
            request,
            cancellationToken);
    }

    public async Task<OrderDto> UpdateStatusAsync(int id, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        if (mediator is not null)
        {
            return await mediator.Send(new UpdateOrderStatusCommand(id, request), cancellationToken);
        }

        return await OrderBusinessLogic.UpdateStatusAsync(
            orderRepository!,
            updateOrderStatusValidator!,
            id,
            request,
            cancellationToken);
    }
}
