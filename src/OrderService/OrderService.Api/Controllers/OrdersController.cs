using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Contracts;
using OrderService.Application.Orders.Commands;
using OrderService.Application.Orders.Queries;
using OrderService.Application.Services;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IMediator mediator;

    [ActivatorUtilitiesConstructor]
    public OrdersController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    public OrdersController(IOrderAppService orderAppService)
        : this(new OrderAppServiceMediatorAdapter(orderAppService))
    {
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrders(CancellationToken cancellationToken)
    {
        var orders = await mediator.Send(new GetOrdersQuery(), cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetOrderById(int id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new GetOrderByIdQuery(id), cancellationToken);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new CreateOrderCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }

    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> UpdateOrderStatus(
        int id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new UpdateOrderStatusCommand(id, request), cancellationToken);
        return Ok(order);
    }

    private sealed class OrderAppServiceMediatorAdapter(IOrderAppService orderAppService) : IMediator
    {
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            object? response = request switch
            {
                GetOrdersQuery => await orderAppService.ListAsync(cancellationToken),
                GetOrderByIdQuery query => await orderAppService.GetByIdAsync(query.Id, cancellationToken),
                CreateOrderCommand command => await orderAppService.CreateAsync(command.Request, cancellationToken),
                UpdateOrderStatusCommand command => await orderAppService.UpdateStatusAsync(command.Id, command.Request, cancellationToken),
                _ => throw new NotSupportedException($"Unsupported request type '{request.GetType().FullName}'.")
            };

            return (TResponse)response!;
        }

        public async Task<object?> Send(object request, CancellationToken cancellationToken = default) =>
            request switch
            {
                GetOrdersQuery => await orderAppService.ListAsync(cancellationToken),
                GetOrderByIdQuery query => await orderAppService.GetByIdAsync(query.Id, cancellationToken),
                CreateOrderCommand command => await orderAppService.CreateAsync(command.Request, cancellationToken),
                UpdateOrderStatusCommand command => await orderAppService.UpdateStatusAsync(command.Id, command.Request, cancellationToken),
                _ => throw new NotSupportedException($"Unsupported request type '{request.GetType().FullName}'.")
            };

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default)
            where TRequest : IRequest =>
            throw new NotSupportedException($"Unsupported request type '{typeof(TRequest).FullName}'.");

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(
            IStreamRequest<TResponse> request,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("Streaming is not supported by this adapter.");

        public IAsyncEnumerable<object?> CreateStream(
            object request,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("Streaming is not supported by this adapter.");

        public Task Publish(object notification, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("Publish is not supported by this adapter.");

        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
            where TNotification : INotification =>
            throw new NotSupportedException("Publish is not supported by this adapter.");

    }
}
