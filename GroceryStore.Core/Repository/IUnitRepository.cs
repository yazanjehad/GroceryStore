using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface IUnitRepository
{
    IReadOnlyList<Unit> GetAll();
    Unit? GetById(int unitId);
    int Create(string unitName);
    int Update(int unitId, string unitName);
    int Delete(int unitId);
}