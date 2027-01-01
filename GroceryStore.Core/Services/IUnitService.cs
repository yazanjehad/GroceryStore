using System;
using GroceryStore.Core.DTOs.Unit;

namespace GroceryStore.Core.Services
{
    public interface IUnitService
    {
        List<UnitResponseDto> GetAll();

        UnitResponseDto GetById(int unitId);

        int Create(CreateUnitDto dto);

        int Update(UpdateUnitDto dto);

        int Delete(int unitId);
    }
}