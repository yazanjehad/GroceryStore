using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface IInventoryBatchRepository
{
    IReadOnlyList<Inventorybatch> GetByProduct(decimal productId);
    Inventorybatch? GetById(decimal batchId);
    decimal Create(Inventorybatch batch);
    int Update(Inventorybatch batch);
    int Delete(decimal batchId);
}
