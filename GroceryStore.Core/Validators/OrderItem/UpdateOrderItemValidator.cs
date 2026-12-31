using System;

using FluentValidation;
using GalaxyTraining.Core.DTOs.OrderItem;

namespace GalaxyTraining.Core.Validators.OrderItem
{
    public class UpdateOrderItemValidator
        : AbstractValidator<UpdateOrderItemDto>
    {
        public UpdateOrderItemValidator()
        {
            RuleFor(x => x.OrderItemId)
                .GreaterThan(0)
                .WithMessage("order_item.id.invalid");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("ERR_INVALID_QTY");
        }
    }
}