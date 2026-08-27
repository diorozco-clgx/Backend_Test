using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using OrderService.Application;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Integrations;
using OrderService.Application.Services;
using OrderService.Infrastructure;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Persistence.Repositories;
using OrderService.Infrastructure.ProductService;

namespace OrderService.Tests;

public sealed class OrderDependencyInjectionTests
{
    [Fact]
    public void AddApplication_RegistersOrderAppServiceAndValidators()
    {
        var services = new ServiceCollection();
        services.AddSingleton(Mock.Of<IOrderRepository>());
        services.AddSingleton(Mock.Of<IProductServiceClient>());

        services.AddApplication();

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IOrderAppService>().Should().NotBeNull();
        provider.GetRequiredService<FluentValidation.IValidator<OrderService.Application.Contracts.CreateOrderRequest>>().Should().NotBeNull();
        provider.GetRequiredService<FluentValidation.IValidator<OrderService.Application.Contracts.UpdateOrderStatusRequest>>().Should().NotBeNull();
    }

    [Fact]
    public void AddInfrastructure_WithMissingConnectionString_ThrowsInvalidOperationException()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ProductService:BaseUrl"] = "https://products.example/"
            })
            .Build();

        var act = () => services.AddInfrastructure(configuration);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*OrderDatabase*");
    }

    [Fact]
    public void AddInfrastructure_WithMissingBaseUrl_ThrowsWhenResolvingProductServiceClient()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:OrderDatabase"] = "Server=(localdb)\\mssqllocaldb;Database=OrderServiceTests;Trusted_Connection=True;"
            })
            .Build();

        services.AddInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var act = () => scope.ServiceProvider.GetRequiredService<IProductServiceClient>();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*ProductService:BaseUrl*");
    }

    [Fact]
    public void AddInfrastructure_WithConfiguration_RegistersRepositoryAndTypedClient()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:OrderDatabase"] = "Server=(localdb)\\mssqllocaldb;Database=OrderServiceTests;Trusted_Connection=True;",
                ["ProductService:BaseUrl"] = "https://products.example/"
            })
            .Build();

        services.AddInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<IOrderRepository>().Should().BeOfType<OrderRepository>();
        scope.ServiceProvider.GetRequiredService<OrderDbContext>().Should().NotBeNull();
        scope.ServiceProvider.GetRequiredService<IProductServiceClient>().Should().BeOfType<ProductServiceClient>();
    }
}
