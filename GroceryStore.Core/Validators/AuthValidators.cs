using System.Text;
using FluentValidation;
using GroceryStore.Core.DTOs.Auth;

namespace GroceryStore.Core.Validators;

public sealed class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("common.validation_failed")
            .MaximumLength(120).WithMessage("common.validation_failed");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("common.validation_failed")
            .MaximumLength(150).WithMessage("common.validation_failed")
            .EmailAddress().WithMessage("common.validation_failed");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("common.validation_failed")
            .MinimumLength(8).WithMessage("common.validation_failed")
            .Must(password => Encoding.UTF8.GetByteCount(password) <= 72)
            .WithMessage("common.validation_failed");

        RuleFor(x => x.Phone)
            .MaximumLength(30).WithMessage("common.validation_failed")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}

public sealed class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("common.validation_failed")
            .MaximumLength(150).WithMessage("common.validation_failed")
            .EmailAddress().WithMessage("common.validation_failed");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("common.validation_failed")
            .Must(password => Encoding.UTF8.GetByteCount(password) <= 72)
            .WithMessage("common.validation_failed");
    }
}