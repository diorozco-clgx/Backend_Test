using FluentValidation;
using OrderService.Application.Contracts;

namespace OrderService.Application.Validation;

public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(request => request.CustomerId)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.Items)
            .NotNull()
            .Must(items => items.Count > 0)
            .WithMessage("At least one order item is required.");

        RuleForEach(request => request.Items)
            .SetValidator(new CreateOrderItemRequestValidator());
    }
}
