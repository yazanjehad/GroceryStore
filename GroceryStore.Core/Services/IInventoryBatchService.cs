using GroceryStore.Core.DTOs.InventoryBatch;

namespace GroceryStore.Core.Services;

public interface IInventoryBatchService
{
    IReadOnlyList<InventoryBatchResponseDto> GetByProduct(decimal productId);
    InventoryBatchResponseDto GetById(decimal batchId);
    decimal Create(CreateInventoryBatchDto input);
    void Update(decimal batchId, UpdateInventoryBatchDto input);
    void Delete(decimal batchId);
}
