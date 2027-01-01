using GroceryStore.Core.DTOs.Category;

namespace GroceryStore.Core.Services;

public interface ICategoryService
{
    IReadOnlyList<CategoryDto> GetAll();
    CategoryDto GetById(int categoryId);
    CategoryDto Create(CreateCategoryDto input);
    void Update(int categoryId, UpdateCategoryDto input);
    void Delete(int categoryId);
}