using FluentValidation;
using ProductService.Domain.Entities;

namespace ProductService.Application.Validation;

public sealed class ProductValidator : AbstractValidator<Product>
{
    public ProductValidator()
    {
        RuleFor(product => product.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name is required.");

        RuleFor(product => product.Price)
            .GreaterThan(0)
            .WithMessage("Price must be greater than 0.");

        RuleFor(product => product.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock must be greater than or equal to 0.");
    }
}
