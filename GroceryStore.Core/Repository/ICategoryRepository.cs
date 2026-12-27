using GroceryStore.Core.Models;
using System.Collections.Generic;

namespace GroceryStore.Core.Repository
{
    public interface ICategoryRepository
    {
        List<Category> GetAllCategories();

        int CreateCategory(Category category);

        int UpdateCategory(Category category);

        int DeleteCategory(int categoryId);
    }
}
