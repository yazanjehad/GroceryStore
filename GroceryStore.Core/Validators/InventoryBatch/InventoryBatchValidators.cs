using FluentValidation;
using GroceryStore.Core.DTOs.InventoryBatch;

namespace GroceryStore.Core.Validators.InventoryBatch;

public sealed class CreateInventoryBatchValidator : AbstractValidator<CreateInventoryBatchDto>
{
    public CreateInventoryBatchValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("common.validation_failed");

        RuleFor(x => x.BatchCode)
            .Cascade(CascadeMode.Stop)
            .Must(code => !string.IsNullOrWhiteSpace(code)).WithMessage("common.validation_failed")
            .MaximumLength(60).WithMessage("common.validation_failed");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("errors.ERR_INVALID_BATCH_QTY");

        RuleFor(x => x.ExpiryDate)
            .Must(date => date is null || date.Value.Date >= DateTime.Today)
            .WithMessage("common.validation_failed");
    }
}

public sealed class UpdateInventoryBatchValidator : AbstractValidator<UpdateInventoryBatchDto>
{
    public UpdateInventoryBatchValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("errors.ERR_INVALID_BATCH_QTY");

        RuleFor(x => x.ExpiryDate)
            .Must(date => date is null || date.Value.Date >= DateTime.Today)
            .WithMessage("common.validation_failed");
    }
}