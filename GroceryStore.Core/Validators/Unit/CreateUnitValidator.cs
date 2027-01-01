using FluentValidation;
using GalaxyTraining.Core.DTOs.Unit;

namespace GalaxyTraining.Core.Validators.Unit
{
    public class CreateUnitValidator : AbstractValidator<CreateUnitDto>
    {
        public CreateUnitValidator()
        {
            RuleFor(x => x.UnitName)
                .NotEmpty()
                .WithMessage("unit.name.required")
                .MaximumLength(50)
                .WithMessage("unit.name.max_length");
        }
    }
}