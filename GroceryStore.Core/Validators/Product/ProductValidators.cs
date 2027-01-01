using FluentValidation;
using GroceryStore.Core.DTOs.Product;

namespace GroceryStore.Core.Validators.Product;

public sealed class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("common.validation_failed");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("common.validation_failed");

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("common.validation_failed")
            .MaximumLength(150).WithMessage("common.validation_failed");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("common.validation_failed");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("errors.ERR_INVALID_PRICE");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("common.validation_failed");
    }
}

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductValidator() => Include(new CreateProductValidator());
}

public sealed class ProductFilterValidator : AbstractValidator<ProductFilterDto>
{
    public ProductFilterValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .When(x => x.CategoryId.HasValue)
            .WithMessage("common.validation_failed");

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => x.Search is not null)
            .WithMessage("common.validation_failed");
    }
}