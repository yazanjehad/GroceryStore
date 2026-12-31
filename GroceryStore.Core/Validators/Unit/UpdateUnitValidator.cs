using FluentValidation;
using GalaxyTraining.Core.DTOs.Unit;

namespace GalaxyTraining.Core.Validators.Unit
{
    public class UpdateUnitValidator : AbstractValidator<UpdateUnitDto>
    {
        public UpdateUnitValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0)
                .WithMessage("unit.id.invalid");

            RuleFor(x => x.UnitName)
                .NotEmpty()
                .WithMessage("unit.name.required")
                .MaximumLength(50)
                .WithMessage("unit.name.max_length");
        }
    }
}