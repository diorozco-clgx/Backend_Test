using FluentValidation;
using ProductService.Application.Abstractions.Persistence;
using ProductService.Application.Abstractions.Services;
using ProductService.Application.Models;
using ProductService.Domain.Entities;

namespace ProductService.Application.Services;

public sealed class ProductAppService(
    IProductRepository productRepository,
    IValidator<Product> productValidator,
    IValidator<GetProductsQuery> productsQueryValidator) : IProductAppService
{
    public async Task<PagedResult<ProductDto>> GetProductsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        await productsQueryValidator.ValidateAndThrowAsync(new GetProductsQuery(page, pageSize), cancellationToken);

        var pagedProducts = await productRepository.GetPagedAsync(page, pageSize, cancellationToken);

        return new PagedResult<ProductDto>(
            pagedProducts.TotalCount,
            pagedProducts.Items.Select(MapToDto).ToList());
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        ValidateProductId(id);

        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product with id {id} was not found.");

        return MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var utcNow = DateTime.UtcNow;
        var product = new Product
        {
            Name = request.Name?.Trim() ?? string.Empty,
            Description = request.Description?.Trim() ?? string.Empty,
            Price = request.Price,
            Stock = request.Stock,
            CreatedAt = utcNow,
            UpdatedAt = utcNow
        };

        await productValidator.ValidateAndThrowAsync(product, cancellationToken);
        await productRepository.AddAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        ValidateProductId(id);
        ArgumentNullException.ThrowIfNull(request);

        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product with id {id} was not found.");

        product.Name = request.Name?.Trim() ?? string.Empty;
        product.Description = request.Description?.Trim() ?? string.Empty;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.UpdatedAt = DateTime.UtcNow;

        await productValidator.ValidateAndThrowAsync(product, cancellationToken);
        await productRepository.UpdateAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(product);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        ValidateProductId(id);

        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product with id {id} was not found.");

        await productRepository.DeleteAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);
    }

    private static ProductDto MapToDto(Product product) =>
        new(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.CreatedAt,
            product.UpdatedAt);

    private static void ValidateProductId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Product id must be greater than zero.", nameof(id));
        }
    }
}
