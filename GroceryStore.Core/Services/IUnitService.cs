using System;

using GalaxyTraining.Core.DTOs.Unit;
using System.Collections.Generic;

namespace GalaxyTraining.Core.Services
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