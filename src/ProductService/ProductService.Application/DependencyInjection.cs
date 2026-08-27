using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductService.Application.Abstractions.Services;
using ProductService.Application.Services;
using ProductService.Application.Validation;

namespace ProductService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<ProductValidator>();
        services.AddScoped<IProductAppService, ProductAppService>();
        return services;
    }
}
