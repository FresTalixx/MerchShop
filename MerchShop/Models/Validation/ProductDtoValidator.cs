using FluentValidation;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Validation;

public class ProductDtoValidator : AbstractValidator<ProductDto>
{
    public ProductDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name cannot be empty")
            .MinimumLength(3).WithMessage("Product name must be at least 3 characters long")
            .MaximumLength(50).WithMessage("Product name must be at most 50 characters long");
        RuleFor(x => x.Price)
            .Must(price => price > 0).WithMessage("Price must be greater than 0");
        RuleFor(x => x.IsAvailable)
            .NotNull().WithMessage("Availability must be specified");
        RuleFor(x => x.Quantity)
            .Must(quantity => quantity > 0).WithMessage("Quantity must be greater than 0");
    }
}