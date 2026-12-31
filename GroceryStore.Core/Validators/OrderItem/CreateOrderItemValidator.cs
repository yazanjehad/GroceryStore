using System;

using FluentValidation;
using GalaxyTraining.Core.DTOs.OrderItem;

namespace GalaxyTraining.Core.Validators.OrderItem
{
    public class CreateOrderItemValidator
        : AbstractValidator<CreateOrderItemDto>
    {
        public CreateOrderItemValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0)
                .WithMessage("order.id.invalid");

            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("product.id.invalid");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("ERR_INVALID_QTY");
        }
    }
}