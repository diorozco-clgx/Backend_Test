using System.Net;
using System.Net.Http;
using System.Text;
using FluentAssertions;
using OrderService.Infrastructure.ProductService;

namespace OrderService.Tests;

public sealed class ProductServiceClientTests
{
    [Fact]
    public async Task GetProductByIdAsync_WhenProductExists_ReturnsDeserializedProduct()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"id":7,"name":"Keyboard","price":45.50,"stock":9}""",
                    Encoding.UTF8,
                    "application/json")
            }))
        {
            BaseAddress = new Uri("https://products.example/")
        };
        var client = new ProductServiceClient(httpClient);

        var result = await client.GetProductByIdAsync(7, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(7);
        result.Name.Should().Be("Keyboard");
        result.Price.Should().Be(45.50m);
        result.Stock.Should().Be(9);
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenProductMissing_ReturnsNull()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound)))
        {
            BaseAddress = new Uri("https://products.example/")
        };
        var client = new ProductServiceClient(httpClient);

        var result = await client.GetProductByIdAsync(77, CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenPayloadIsEmpty_ThrowsInvalidOperationException()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("null", Encoding.UTF8, "application/json")
            }))
        {
            BaseAddress = new Uri("https://products.example/")
        };
        var client = new ProductServiceClient(httpClient);

        var act = () => client.GetProductByIdAsync(5, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*empty payload*");
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(responder(request));
        }
    }
}
