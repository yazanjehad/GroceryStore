using FluentValidation;
using GroceryStore.Core.DTOs.Roles;

namespace GroceryStore.Core.Validators;

public sealed class CreateRoleValidator : AbstractValidator<CreateRoleDto>
{
    public CreateRoleValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("common.validation_failed").MaximumLength(50).WithMessage("common.validation_failed");
    }
}

public sealed class UpdateRoleValidator : AbstractValidator<UpdateRoleDto>
{
    public UpdateRoleValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("common.validation_failed").MaximumLength(50).WithMessage("common.validation_failed");
    }
}
