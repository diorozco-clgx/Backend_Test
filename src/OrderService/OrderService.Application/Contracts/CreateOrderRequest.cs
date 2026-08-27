namespace OrderService.Application.Contracts;

public sealed record CreateOrderRequest(
    string CustomerId,
    IReadOnlyList<CreateOrderItemRequest> Items);

public sealed record CreateOrderItemRequest(
    int ProductId,
    int Quantity,
    decimal UnitPrice);
