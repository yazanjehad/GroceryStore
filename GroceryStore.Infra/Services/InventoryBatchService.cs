using FluentValidation;
using GroceryStore.Core.DTOs.InventoryBatch;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class InventoryBatchService(
    IInventoryBatchRepository repository,
    IValidator<CreateInventoryBatchDto> createValidator,
    IValidator<UpdateInventoryBatchDto> updateValidator) : IInventoryBatchService
{
    public IReadOnlyList<InventoryBatchResponseDto> GetByProduct(decimal productId)
    {
        if (productId <= 0)
            throw new ArgumentOutOfRangeException(nameof(productId), "common.validation_failed");

        return repository.GetByProduct(productId).Select(ToResponse).ToList();
    }

    public InventoryBatchResponseDto GetById(decimal batchId)
    {
        if (batchId <= 0)
            throw new ArgumentOutOfRangeException(nameof(batchId), "common.validation_failed");

        var batch = repository.GetById(batchId)
            ?? throw new KeyNotFoundException("common.not_found");

        return ToResponse(batch);
    }

    public decimal Create(CreateInventoryBatchDto input)
    {
        createValidator.ValidateAndThrow(input);

        return repository.Create(new Inventorybatch
        {
            ProductId = input.ProductId,
            BatchCode = input.BatchCode.Trim(),
            Quantity = input.Quantity,
            ExpiryDate = input.ExpiryDate?.Date
        });
    }

    public void Update(decimal batchId, UpdateInventoryBatchDto input)
    {
        if (batchId <= 0)
            throw new ArgumentOutOfRangeException(nameof(batchId), "common.validation_failed");

        updateValidator.ValidateAndThrow(input);

        var affected = repository.Update(new Inventorybatch
        {
            BatchId = batchId,
            Quantity = input.Quantity,
            ExpiryDate = input.ExpiryDate?.Date
        });

        if (affected == 0)
            throw new KeyNotFoundException("common.not_found");
    }

    public void Delete(decimal batchId)
    {
        if (batchId <= 0)
            throw new ArgumentOutOfRangeException(nameof(batchId), "common.validation_failed");

        if (repository.Delete(batchId) == 0)
            throw new KeyNotFoundException("common.not_found");
    }

    private static InventoryBatchResponseDto ToResponse(Inventorybatch batch)
    {
        var expired = batch.ExpiryDate is { } expiryDate && expiryDate.Date < DateTime.Today;
        var available = expired ? 0m : batch.Quantity;

        return new(
            batch.BatchId,
            batch.ProductId,
            batch.BatchCode,
            batch.Quantity,
            batch.ExpiryDate,
            batch.ReceivedAt,
            expired,
            available);
    }
}