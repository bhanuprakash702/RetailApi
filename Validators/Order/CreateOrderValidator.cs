using FluentValidation;
using WebAPI.Models.DTOs;

namespace WebAPI.Validators;

public class CreateOrderValidator
    : AbstractValidator<CreateOrderDto>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Items)
            .NotEmpty();
    }
}