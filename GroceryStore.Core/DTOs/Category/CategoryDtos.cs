namespace GroceryStore.Core.DTOs.Category;

public sealed record CategoryDto(int CategoryId, string Name, string? Description);
public sealed record CreateCategoryDto(string Name, string? Description);
public sealed record UpdateCategoryDto(string Name, string? Description);