using FluentValidation;
using OrderService.Domain.Entities;

namespace OrderService.Application.Validation;

public sealed class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator()
    {
        RuleFor(order => order.CustomerId)
            .NotEmpty();

        RuleFor(order => order.TotalAmount)
            .GreaterThan(0);

        RuleFor(order => order.Items)
            .NotEmpty();

        RuleForEach(order => order.Items)
            .ChildRules(item =>
            {
                item.RuleFor(orderItem => orderItem.ProductId)
                    .GreaterThan(0);

                item.RuleFor(orderItem => orderItem.Quantity)
                    .GreaterThan(0);

                item.RuleFor(orderItem => orderItem.UnitPrice)
                    .GreaterThan(0);
            });
    }
}
