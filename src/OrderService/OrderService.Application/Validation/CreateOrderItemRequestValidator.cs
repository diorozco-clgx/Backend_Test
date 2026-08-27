using FluentValidation;
using OrderService.Application.Contracts;

namespace OrderService.Application.Validation;

public sealed class CreateOrderItemRequestValidator : AbstractValidator<CreateOrderItemRequest>
{
    public CreateOrderItemRequestValidator()
    {
        RuleFor(item => item.ProductId)
            .GreaterThan(0);

        RuleFor(item => item.Quantity)
            .GreaterThan(0);

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0);
    }
}
