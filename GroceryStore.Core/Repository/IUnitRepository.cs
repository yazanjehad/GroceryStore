using GalaxyTraining.Core.Models;
using System.Collections.Generic;

namespace GalaxyTraining.Core.Repository
{
    public interface IUnitRepository
    {
        List<Unit> GetAllUnits();

        int CreateUnit(Unit unit);

        int UpdateUnit(Unit unit);

        int DeleteUnit(int unitId);
    }
}