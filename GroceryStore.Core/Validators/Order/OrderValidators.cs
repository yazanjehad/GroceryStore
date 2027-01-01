using FluentValidation;
using GroceryStore.Core.DTOs.Order;
namespace GroceryStore.Core.Validators.Order;

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.CustomerName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("common.validation_failed")
            .MaximumLength(120).WithMessage("common.validation_failed");

        RuleFor(x => x.CustomerPhone)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("common.validation_failed")
            .MaximumLength(30).WithMessage("common.validation_failed");

        RuleFor(x => x.DeliveryAddress)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("common.validation_failed")
            .MaximumLength(400).WithMessage("common.validation_failed");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("common.validation_failed");

        RuleForEach(x => x.Items)
            .NotNull().WithMessage("common.validation_failed")
            .ChildRules(item =>
            {
                item.RuleFor(x => x.ProductId)
                    .GreaterThan(0).WithMessage("common.validation_failed");

                item.RuleFor(x => x.Quantity)
                    .GreaterThan(0).WithMessage("errors.ERR_INVALID_QTY");
            });
    }
}

public sealed class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatusDto>
{
    public UpdateOrderStatusValidator()
    {
        RuleFor(x => x.Status)
            .Must(status => status?.Trim().ToUpperInvariant() is
                "CONFIRMED" or "SHIPPED" or "DELIVERED" or "CANCELLED")
            .WithMessage("common.validation_failed");
    }
}