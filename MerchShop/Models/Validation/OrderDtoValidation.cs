using FluentValidation;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Validation;

public class OrderDtoValidation : AbstractValidator<CreateOrderDto>
{
    public OrderDtoValidation()
    {
        RuleFor(x => x.Items)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Items are required")
            .NotEmpty().WithMessage("An order must contain at least one item")
            .Must(items => items.Select(item => item.ProductId).Distinct().Count() == items.Count)
            .WithMessage("A product can only appear once in an order");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId)
                .GreaterThan(0u).WithMessage("Product ID must be greater than 0");
            item.RuleFor(x => x.Quantity)
                .GreaterThan(0u).WithMessage("Quantity must be greater than 0");
        });
    }
}