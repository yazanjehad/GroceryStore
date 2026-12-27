<<<<<<< HEAD
﻿using System;

public class Class1
{
	public Class1()
	{
	}
}
=======
﻿using Dapper;
using GalaxyTraining.Core.Models;
using GalaxyTraining.Core.Repository;
using GalaxyTraining.Infra.Common;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GalaxyTraining.Infra.Repository
{
    public class UnitRepository : IUnitRepository
    {
        private readonly IDbContext dbContext;

        public UnitRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        // GET ALL UNITS
        public List<Unit> GetAllUnits()
        {
            return dbContext.Connection
                .Query<Unit>(
                    "PKG_CATALOG.SP_UNIT_GET_ALL",
                    commandType: CommandType.StoredProcedure
                ).ToList();
        }

        // CREATE UNIT
        public int CreateUnit(Unit unit)
        {
            var parameters = new DynamicParameters();

            parameters.Add("p_unit_name", unit.UnitName, DbType.String);

            parameters.Add(
                "p_unit_id",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_CATALOG.SP_UNIT_CREATE",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("p_unit_id");
        }

        // UPDATE UNIT
        public int UpdateUnit(Unit unit)
        {
            var parameters = new DynamicParameters();

            parameters.Add("p_unit_id", unit.UnitId, DbType.Int32);
            parameters.Add("p_unit_name", unit.UnitName, DbType.String);

            parameters.Add(
                "p_rows",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_CATALOG.SP_UNIT_UPDATE",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("p_rows");
        }

        // DELETE UNIT
        public int DeleteUnit(int unitId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("p_unit_id", unitId, DbType.Int32);

            parameters.Add(
                "p_rows",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_CATALOG.SP_UNIT_DELETE",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("p_rows");
        }
    }
}
>>>>>>> origin/feature/repo-category
