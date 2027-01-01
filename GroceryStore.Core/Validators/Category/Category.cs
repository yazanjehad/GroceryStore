using FluentValidation;
using GroceryStore.Core.DTOs.Category;

namespace GroceryStore.Core.Validators.Category;

public sealed class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.category_name_required")
            .MaximumLength(100).WithMessage("validation.category_name_max_length");

        RuleFor(x => x.Description)
            .MaximumLength(400)
            .When(x => x.Description is not null)
            .WithMessage("validation.category_description_max_length");
    }
}

public sealed class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
{
    public UpdateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.category_name_required")
            .MaximumLength(100).WithMessage("validation.category_name_max_length");

        RuleFor(x => x.Description)
            .MaximumLength(400)
            .When(x => x.Description is not null)
            .WithMessage("validation.category_description_max_length");
    }
}