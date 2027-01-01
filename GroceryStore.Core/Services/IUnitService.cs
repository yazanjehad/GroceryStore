using GroceryStore.Core.DTOs.Unit;

namespace GroceryStore.Core.Services;

public interface IUnitService
{
    IReadOnlyList<UnitResponseDto> GetAll();
    UnitResponseDto GetById(int unitId);
    UnitResponseDto Create(CreateUnitDto input);
    void Update(int unitId, UpdateUnitDto input);
    void Delete(int unitId);
}