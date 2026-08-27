using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using OrderService.Application.Integrations;

namespace OrderService.Infrastructure.ProductService;

public sealed class ProductServiceClient(HttpClient httpClient) : IProductServiceClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ProductServiceProductDto?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"api/products/{productId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var product = await response.Content.ReadFromJsonAsync<ProductServiceProductDto>(SerializerOptions, cancellationToken);

        if (product is null)
        {
            throw new InvalidOperationException($"Product service returned an empty payload for product {productId}.");
        }

        return product;
    }
}
