namespace ProductService.Application.Models;

public sealed record CreateProductRequest(
    string? Name,
    string? Description,
    decimal Price,
    int Stock);
