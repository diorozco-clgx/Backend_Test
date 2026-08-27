using FluentValidation;
using FluentValidation.Results;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Contracts;
using OrderService.Application.Integrations;
using OrderService.Domain.Entities;

namespace OrderService.Application.Orders;

internal static class OrderBusinessLogic
{
    public static async Task<IReadOnlyList<OrderDto>> ListAsync(
        IOrderRepository orderRepository,
        CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.ListAsync(cancellationToken);
        return orders.Select(MapOrder).ToList();
    }

    public static async Task<OrderDto?> GetByIdAsync(
        IOrderRepository orderRepository,
        int id,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        return order is null ? null : MapOrder(order);
    }

    public static async Task<OrderDto> CreateAsync(
        IOrderRepository orderRepository,
        IProductServiceClient productServiceClient,
        IValidator<CreateOrderRequest> createOrderValidator,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        await createOrderValidator.ValidateAndThrowAsync(request, cancellationToken);

        var validationFailures = new List<ValidationFailure>();

        for (var index = 0; index < request.Items.Count; index++)
        {
            var item = request.Items[index];
            var product = await productServiceClient.GetProductByIdAsync(item.ProductId, cancellationToken);

            if (product is null)
            {
                validationFailures.Add(new ValidationFailure($"Items[{index}].ProductId", $"Product {item.ProductId} does not exist."));
                continue;
            }

            if (product.Stock < item.Quantity)
            {
                validationFailures.Add(
                    new ValidationFailure(
                        $"Items[{index}].Quantity",
                        $"Requested quantity for product {item.ProductId} exceeds available stock ({product.Stock})."));
            }
        }

        if (validationFailures.Count > 0)
        {
            throw new ValidationException(validationFailures);
        }

        var order = new Order
        {
            CustomerId = request.CustomerId.Trim(),
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalAmount = request.Items.Sum(item => item.UnitPrice * item.Quantity),
            Items = request.Items
                .Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                })
                .ToList()
        };

        await orderRepository.AddAsync(order, cancellationToken);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return MapOrder(order);
    }

    public static async Task<OrderDto> UpdateStatusAsync(
        IOrderRepository orderRepository,
        IValidator<UpdateOrderStatusRequest> updateOrderStatusValidator,
        int id,
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        await updateOrderStatusValidator.ValidateAndThrowAsync(request, cancellationToken);

        var order = await orderRepository.GetTrackedByIdAsync(id, cancellationToken);

        if (order is null)
        {
            throw new KeyNotFoundException($"Order {id} was not found.");
        }

        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var nextStatus))
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(request.Status), $"'{request.Status}' is not a valid order status.")]);
        }

        if (!IsValidTransition(order.Status, nextStatus))
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(request.Status), $"Cannot transition order {id} from {order.Status} to {nextStatus}.")]);
        }

        order.Status = nextStatus;
        orderRepository.Update(order);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return MapOrder(order);
    }

    private static bool IsValidTransition(OrderStatus currentStatus, OrderStatus nextStatus)
    {
        return currentStatus switch
        {
            OrderStatus.Pending => nextStatus is OrderStatus.Confirmed or OrderStatus.Cancelled,
            OrderStatus.Confirmed => nextStatus is OrderStatus.Processing or OrderStatus.Cancelled,
            OrderStatus.Processing => nextStatus is OrderStatus.Shipped or OrderStatus.Cancelled,
            OrderStatus.Shipped => nextStatus == OrderStatus.Delivered,
            _ => false
        };
    }

    private static OrderDto MapOrder(Order order)
    {
        return new OrderDto(
            order.Id,
            order.CustomerId,
            order.Status,
            order.TotalAmount,
            order.OrderDate,
            order.Items
                .OrderBy(item => item.Id)
                .Select(item => new OrderItemDto(item.Id, item.ProductId, item.Quantity, item.UnitPrice))
                .ToList());
    }
}
