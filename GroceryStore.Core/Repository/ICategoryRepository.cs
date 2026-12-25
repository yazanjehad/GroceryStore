using GalaxyTraining.Core.Models;
using System.Collections.Generic;

namespace GalaxyTraining.Core.Repository
{
    public interface ICategoryRepository
    {
        List<Category> GetAllCategories();

        int CreateCategory(Category category);

        int UpdateCategory(Category category);

        int DeleteCategory(int categoryId);
    }
}