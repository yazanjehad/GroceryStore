using FluentValidation;
using GroceryStore.Core.DTOs.OrderItem;

namespace GroceryStore.Core.Validators.OrderItem;

public sealed class CreateOrderItemValidator : AbstractValidator<CreateOrderItemDto>
{
    public CreateOrderItemValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0).WithMessage("validation.order_id_invalid");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("validation.product_id_invalid");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("errors.ERR_INVALID_QTY");
    }
}

public sealed class UpdateOrderItemValidator : AbstractValidator<UpdateOrderItemDto>
{
    public UpdateOrderItemValidator()
    {
        RuleFor(x => x.OrderItemId)
            .GreaterThan(0).WithMessage("validation.order_item_id_invalid");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("errors.ERR_INVALID_QTY");
    }
}