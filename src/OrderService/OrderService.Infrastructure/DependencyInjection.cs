using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Integrations;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.ProductService;
using OrderService.Infrastructure.Persistence.Repositories;
using Polly;
using Polly.Extensions.Http;

namespace OrderService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("OrderDatabase")
            ?? throw new InvalidOperationException("Connection string 'OrderDatabase' was not found.");

        services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlServer(connectionString, sqlServer =>
                sqlServer.MigrationsAssembly(typeof(OrderDbContext).Assembly.FullName)));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddHttpClient<IProductServiceClient, ProductServiceClient>((serviceProvider, client) =>
            {
                var baseUrl = configuration["ProductService:BaseUrl"];

                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    throw new InvalidOperationException("Configuration value 'ProductService:BaseUrl' was not found.");
                }

                client.BaseAddress = new Uri(baseUrl);
            })
            .AddPolicyHandler(GetRetryPolicy());

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }
}
