using GroceryStore.Core.Models;
using System.Collections.Generic;


namespace GroceryStore.Core.Repository
{
    public interface IUnitRepository
    {
        List<Unit> GetAllUnits();

        int CreateUnit(Unit unit);

        int UpdateUnit(Unit unit);

        int DeleteUnit(int unitId);
    }
}
