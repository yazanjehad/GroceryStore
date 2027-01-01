using FluentValidation;
using GroceryStore.Core.DTOs.Unit;

namespace GroceryStore.Core.Validators.Unit;

public sealed class CreateUnitValidator : AbstractValidator<CreateUnitDto>
{
    public CreateUnitValidator()
    {
        RuleFor(x => x.UnitName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.unit_name_required")
            .MaximumLength(50).WithMessage("validation.unit_name_max_length");
    }
}

public sealed class UpdateUnitValidator : AbstractValidator<UpdateUnitDto>
{
    public UpdateUnitValidator()
    {
        RuleFor(x => x.UnitName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.unit_name_required")
            .MaximumLength(50).WithMessage("validation.unit_name_max_length");
    }
}