using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Contracts;
using OrderService.Application.Orders.Commands;
using OrderService.Application.Orders.Queries;
using OrderService.Application.Services;
using OrderService.Api.Models;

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

    /// <summary>
    /// Gets all orders by dispatching a <see cref="GetOrdersQuery" /> through MediatR.
    /// </summary>
    /// <response code="200">Returns the current list of orders.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrders(CancellationToken cancellationToken)
    {
        var orders = await mediator.Send(new GetOrdersQuery(), cancellationToken);
        return Ok(orders);
    }

    /// <summary>
    /// Gets a single order by id by dispatching a <see cref="GetOrderByIdQuery" /> through MediatR.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <response code="200">Returns the requested order.</response>
    /// <response code="404">Returned when the order does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetOrderById(int id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new GetOrderByIdQuery(id), cancellationToken);
        return order is null
            ? NotFound(ApiErrorResponseFactory.Create(
                HttpContext,
                StatusCodes.Status404NotFound,
                $"Order {id} was not found."))
            : Ok(order);
    }

    /// <summary>
    /// Creates a new order by dispatching a <see cref="CreateOrderCommand" /> through MediatR.
    /// </summary>
    /// <param name="request">The order creation payload.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <response code="201">Returns the created order.</response>
    /// <response code="400">Returned when validation or business rules fail.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new CreateOrderCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }

    /// <summary>
    /// Updates an order's status by dispatching an <see cref="UpdateOrderStatusCommand" /> through MediatR.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="request">The status update payload.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <response code="200">Returns the updated order.</response>
    /// <response code="400">Returned when the status change is invalid.</response>
    /// <response code="404">Returned when the order does not exist.</response>
    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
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
