using GroceryStore.Core.DTOs.InventoryBatch;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class InventoryBatchService(IInventoryBatchRepository repository) : IInventoryBatchService
{
    public IReadOnlyList<InventoryBatchResponseDto> GetByProduct(decimal productId) =>
        repository.GetByProduct(productId).Select(ToResponse).ToList();

    public InventoryBatchResponseDto GetById(decimal batchId) =>
        ToResponse(repository.GetById(batchId) ?? throw new KeyNotFoundException());

    public decimal Create(CreateInventoryBatchDto input)
    {
        CheckQuantity(input.Quantity);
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
        CheckQuantity(input.Quantity);
        if (repository.Update(new Inventorybatch
        {
            BatchId = batchId,
            Quantity = input.Quantity,
            ExpiryDate = input.ExpiryDate?.Date
        }) == 0)
            throw new KeyNotFoundException();
    }

    public void Delete(decimal batchId)
    {
        if (repository.Delete(batchId) == 0)
            throw new KeyNotFoundException();
    }

    private static void CheckQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("ERR_INVALID_BATCH_QTY");
    }

    private static InventoryBatchResponseDto ToResponse(Inventorybatch batch)
    {
        var expired = batch.ExpiryDate is { } expiryDate && expiryDate.Date < DateTime.Today;
        return new(batch.BatchId, batch.ProductId, batch.BatchCode, batch.Quantity, batch.ExpiryDate,
            batch.ReceivedAt, expired, expired ? 0 : batch.Quantity);
    }
}
