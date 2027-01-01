using FluentValidation;
using GroceryStore.Core.DTOs.Roles;

namespace GroceryStore.Core.Validators.Role;

public sealed class CreateRoleValidator : AbstractValidator<CreateRoleDto>
{
    public CreateRoleValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.role_name_required")
            .MaximumLength(50).WithMessage("validation.role_name_max_length");
    }
}

public sealed class UpdateRoleValidator : AbstractValidator<UpdateRoleDto>
{
    public UpdateRoleValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.role_name_required")
            .MaximumLength(50).WithMessage("validation.role_name_max_length");
    }
}