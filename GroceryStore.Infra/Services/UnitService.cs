using System;
using FluentValidation;
using GalaxyTraining.Core.DTOs.Unit;
using GalaxyTraining.Core.Models;
using GalaxyTraining.Core.Repository;
using GalaxyTraining.Core.Services;
using System.Collections.Generic;
using System.Linq;

namespace GalaxyTraining.Infra.Services
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository unitRepository;

        private readonly IValidator<CreateUnitDto> createValidator;

        private readonly IValidator<UpdateUnitDto> updateValidator;

        public UnitService(
            IUnitRepository _unitRepository,
            IValidator<CreateUnitDto> _createValidator,
            IValidator<UpdateUnitDto> _updateValidator)
        {
            unitRepository = _unitRepository;
            createValidator = _createValidator;
            updateValidator = _updateValidator;
        }

        // GET ALL
        public List<UnitResponseDto> GetAll()
        {
            var units = unitRepository.GetAllUnits();

            return units.Select(u => new UnitResponseDto
            {
                UnitId = u.UnitId,
                UnitName = u.UnitName
            }).ToList();
        }

        // GET BY ID
        public UnitResponseDto GetById(int unitId)
        {
            if (unitId <= 0)
                throw new ValidationException("unit.id.invalid");

            var unit = unitRepository.GetUnitById(unitId);

            if (unit == null)
                throw new KeyNotFoundException("common.not_found");

            return new UnitResponseDto
            {
                UnitId = unit.UnitId,
                UnitName = unit.UnitName
            };
        }

        // CREATE
        public int Create(CreateUnitDto dto)
        {
            createValidator.ValidateAndThrow(dto);

            var unit = new Unit
            {
                UnitName = dto.UnitName.Trim()
            };

            // ERR_UNIT_EXISTS is handled by GlobalExceptionMiddleware
            return unitRepository.CreateUnit(unit);
        }

        // UPDATE
        public int Update(UpdateUnitDto dto)
        {
            updateValidator.ValidateAndThrow(dto);

            var existingUnit = unitRepository.GetUnitById(dto.UnitId);

            if (existingUnit == null)
                throw new KeyNotFoundException("common.not_found");

            var unit = new Unit
            {
                UnitId = dto.UnitId,
                UnitName = dto.UnitName.Trim()
            };

            var result = unitRepository.UpdateUnit(unit);

            if (result == 0)
                throw new KeyNotFoundException("common.not_found");

            return result;
        }

        // DELETE
        public int Delete(int unitId)
        {
            if (unitId <= 0)
                throw new ValidationException("unit.id.invalid");

            var existingUnit = unitRepository.GetUnitById(unitId);

            if (existingUnit == null)
                throw new KeyNotFoundException("common.not_found");

            var result = unitRepository.DeleteUnit(unitId);

            if (result == 0)
                throw new KeyNotFoundException("common.not_found");

            return result;
        }
    }
}