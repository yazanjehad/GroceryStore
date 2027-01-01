using System.Text;
using FluentValidation;
using GroceryStore.Core.DTOs.Auth;

namespace GroceryStore.Core.Validators.Auth;

public sealed class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.FullName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.full_name_required")
            .MaximumLength(120).WithMessage("validation.full_name_max_length");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.email_required")
            .MaximumLength(150).WithMessage("validation.email_max_length")
            .EmailAddress().WithMessage("validation.email_invalid");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.password_required")
            .MinimumLength(8).WithMessage("validation.password_min_length")
            .Must(password => Encoding.UTF8.GetByteCount(password) <= 72)
            .WithMessage("validation.password_max_bytes");

        RuleFor(x => x.Phone)
            .MaximumLength(30).WithMessage("validation.phone_max_length")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}

public sealed class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.email_required")
            .MaximumLength(150).WithMessage("validation.email_max_length")
            .EmailAddress().WithMessage("validation.email_invalid");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("validation.password_required")
            .Must(password => Encoding.UTF8.GetByteCount(password) <= 72)
            .WithMessage("validation.password_max_bytes");
    }
}