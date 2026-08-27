using OrderService.Domain.Entities;

namespace OrderService.Application.Contracts;

public sealed record OrderDto(
    int Id,
    string CustomerId,
    OrderStatus Status,
    decimal TotalAmount,
    DateTime OrderDate,
    IReadOnlyList<OrderItemDto> Items);

public sealed record OrderItemDto(
    int Id,
    int ProductId,
    int Quantity,
    decimal UnitPrice);
