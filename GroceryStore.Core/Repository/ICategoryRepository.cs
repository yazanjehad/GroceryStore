using GroceryStore.Core.DTOs.Category;
using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface ICategoryRepository
{
    IReadOnlyList<Category> GetAll();
    Category? GetById(int categoryId);
    int Create(string name, string? description);
    int Update(int categoryId, string name, string? description);
    int Delete(int categoryId);
}