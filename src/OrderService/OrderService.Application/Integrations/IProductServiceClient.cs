namespace OrderService.Application.Integrations;

public interface IProductServiceClient
{
    Task<ProductServiceProductDto?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);
}

public sealed record ProductServiceProductDto(
    int Id,
    string Name,
    decimal Price,
    int Stock);
