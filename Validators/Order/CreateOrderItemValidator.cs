using FluentValidation;
using WebAPI.Models.DTOs;

namespace WebAPI.Validators;

public class CreateOrderItemValidator
    : AbstractValidator<CreateOrderItemDto>
{
    public CreateOrderItemValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0);

        RuleFor(x => x.Quantity)
            .GreaterThan(0);
    }
}