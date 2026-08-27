using FluentValidation;
using OrderService.Application.Contracts;

namespace OrderService.Application.Validation;

public sealed class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
{
    public UpdateOrderStatusRequestValidator()
    {
        RuleFor(request => request.Status)
            .NotEmpty();
    }
}
