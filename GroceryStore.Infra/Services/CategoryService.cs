using FluentValidation;
using GroceryStore.Core.DTOs.Category;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class CategoryService(
    ICategoryRepository categories,
    IValidator<CreateCategoryDto> createValidator,
    IValidator<UpdateCategoryDto> updateValidator) : ICategoryService
{
    public IReadOnlyList<CategoryDto> GetAll() =>
        categories.GetAll().Select(ToDto).ToList();

    public CategoryDto GetById(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId), "validation.category_id_invalid");

        var category = categories.GetById(categoryId) ?? throw new KeyNotFoundException();
        return ToDto(category);
    }

    public CategoryDto Create(CreateCategoryDto input)
    {
        createValidator.ValidateAndThrow(input);

        var name = input.Name.Trim();
        var description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim();
        var id = categories.Create(name, description);
        return new CategoryDto(id, name, description);
    }

    public void Update(int categoryId, UpdateCategoryDto input)
    {
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId), "validation.category_id_invalid");

        updateValidator.ValidateAndThrow(input);

        _ = categories.GetById(categoryId) ?? throw new KeyNotFoundException();

        var name = input.Name.Trim();
        var description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim();

        if (categories.Update(categoryId, name, description) == 0)
            throw new KeyNotFoundException();
    }

    public void Delete(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId), "validation.category_id_invalid");

        _ = categories.GetById(categoryId) ?? throw new KeyNotFoundException();

        if (categories.Delete(categoryId) == 0)
            throw new KeyNotFoundException();
    }

    private static CategoryDto ToDto(Category c) =>
        new((int)c.CategoryId, c.Name, c.Description);
}