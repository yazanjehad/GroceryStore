using FluentValidation;
using GalaxyTraining.Core.DTOs.Category;

namespace GalaxyTraining.Core.Validators.Category
{
    public class UpdateCategoryValidator
        : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.CategoryId)
                .GreaterThan(0)
                .WithMessage("Invalid Category ID");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Category name is required")
                .MaximumLength(100)
                .WithMessage("Category name cannot exceed 100 characters");

            RuleFor(x => x.Description)
                .MaximumLength(400)
                .WithMessage("Description cannot exceed 400 characters");
        }
    }
}
