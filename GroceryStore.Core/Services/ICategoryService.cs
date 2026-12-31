using GalaxyTraining.Core.DTOs.Category;
using System.Collections.Generic;

namespace GalaxyTraining.Core.Services
{
    public interface ICategoryService
    {
        List<CategoryDto> GetAllCategories();

        int CreateCategory(CreateCategoryDto dto);

        int UpdateCategory(UpdateCategoryDto dto);

        int DeleteCategory(int categoryId);
    }
}