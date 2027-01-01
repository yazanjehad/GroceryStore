using GroceryStore.Core.DTOs.Unit;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class UnitService(IUnitRepository units) : IUnitService
{
    public IReadOnlyList<UnitResponseDto> GetAll() =>
        units.GetAll().Select(ToDto).ToList();

    public UnitResponseDto GetById(int unitId)
    {
        if (unitId <= 0)
            throw new ArgumentOutOfRangeException(nameof(unitId), "validation.unit_id_invalid");

        var unit = units.GetById(unitId) ?? throw new KeyNotFoundException();
        return ToDto(unit);
    }

    public UnitResponseDto Create(CreateUnitDto input)
    {
        var name = input.UnitName.Trim();
        var id = units.Create(name);
        return new UnitResponseDto(id, name);
    }

    public void Update(int unitId, UpdateUnitDto input)
    {
        if (unitId <= 0)
            throw new ArgumentOutOfRangeException(nameof(unitId), "validation.unit_id_invalid");

        _ = units.GetById(unitId) ?? throw new KeyNotFoundException();

        var name = input.UnitName.Trim();
        if (units.Update(unitId, name) == 0)
            throw new KeyNotFoundException();
    }

    public void Delete(int unitId)
    {
        if (unitId <= 0)
            throw new ArgumentOutOfRangeException(nameof(unitId), "validation.unit_id_invalid");

        _ = units.GetById(unitId) ?? throw new KeyNotFoundException();

        if (units.Delete(unitId) == 0)
            throw new KeyNotFoundException();
    }

    private static UnitResponseDto ToDto(Unit u) =>
        new((int)u.UnitId, u.UnitName);
}