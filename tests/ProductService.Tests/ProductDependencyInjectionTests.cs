using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using ProductService.Application;
using ProductService.Application.Abstractions.Persistence;
using ProductService.Application.Abstractions.Services;
using ProductService.Application.Models;
using ProductService.Domain.Entities;
using ProductService.Infrastructure;
using ProductService.Infrastructure.Persistence;
using ProductService.Infrastructure.Persistence.Repositories;

namespace ProductService.Tests;

public sealed class ProductDependencyInjectionTests
{
    [Fact]
    public void AddApplication_RegistersProductAppServiceAndValidators()
    {
        var services = new ServiceCollection();
        services.AddSingleton(Mock.Of<IProductRepository>());

        services.AddApplication();

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IProductAppService>().Should().NotBeNull();
        provider.GetRequiredService<FluentValidation.IValidator<Product>>().Should().NotBeNull();
        provider.GetRequiredService<FluentValidation.IValidator<GetProductsQuery>>().Should().NotBeNull();
    }

    [Fact]
    public void AddInfrastructure_WithMissingConnectionString_ThrowsInvalidOperationException()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection()
            .Build();

        var act = () => services.AddInfrastructure(configuration);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*ProductDatabase*");
    }

    [Fact]
    public void AddInfrastructure_WithConnectionString_RegistersRepositoryAndDbContext()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:ProductDatabase"] = "Server=(localdb)\\mssqllocaldb;Database=ProductServiceTests;Trusted_Connection=True;"
            })
            .Build();

        services.AddInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<IProductRepository>().Should().BeOfType<ProductRepository>();
        scope.ServiceProvider.GetRequiredService<ProductDbContext>().Should().NotBeNull();
    }
}
