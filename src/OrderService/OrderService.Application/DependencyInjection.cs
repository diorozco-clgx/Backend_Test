using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Contracts;
using OrderService.Application.Services;
using OrderService.Application.Validation;

namespace OrderService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<OrderValidator>();
        services.AddScoped<IOrderAppService>(serviceProvider =>
        {
            var mediator = serviceProvider.GetService<IMediator>();
            if (mediator is not null)
            {
                return new OrderAppService(mediator);
            }

            return new OrderAppService(
                serviceProvider.GetRequiredService<OrderService.Application.Abstractions.Persistence.IOrderRepository>(),
                serviceProvider.GetRequiredService<OrderService.Application.Integrations.IProductServiceClient>(),
                serviceProvider.GetRequiredService<IValidator<CreateOrderRequest>>(),
                serviceProvider.GetRequiredService<IValidator<UpdateOrderStatusRequest>>());
        });

        return services;
    }
}
