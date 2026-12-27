using Dapper;
using GalaxyTraining.Core.Models;
using GalaxyTraining.Core.Repository;
using GalaxyTraining.Infra.Common;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GalaxyTraining.Infra.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IDbContext dbContext;

        public CategoryRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        // GET ALL CATEGORIES
        public List<Category> GetAllCategories()
        {
            return dbContext.Connection
                .Query<Category>(
                    "PKG_CATALOG.SP_CATEGORY_GET_ALL",
                    commandType: CommandType.StoredProcedure
                ).ToList();
        }

        // CREATE CATEGORY
        public int CreateCategory(Category category)
        {
            var parameters = new DynamicParameters();

            parameters.Add("p_name", category.Name, DbType.String);
            parameters.Add("p_description", category.Description, DbType.String);

            parameters.Add(
                "p_category_id",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_CATALOG.SP_CATEGORY_CREATE",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("p_category_id");
        }

        // UPDATE CATEGORY
        public int UpdateCategory(Category category)
        {
            var parameters = new DynamicParameters();

            parameters.Add("p_category_id", category.CategoryId, DbType.Int32);
            parameters.Add("p_name", category.Name, DbType.String);
            parameters.Add("p_description", category.Description, DbType.String);

            parameters.Add(
                "p_rows",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_CATALOG.SP_CATEGORY_UPDATE",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("p_rows");
        }

        // DELETE CATEGORY
        public int DeleteCategory(int categoryId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("p_category_id", categoryId, DbType.Int32);

            parameters.Add(
                "p_rows",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_CATALOG.SP_CATEGORY_DELETE",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("p_rows");
        }
    }
}