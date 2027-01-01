namespace GroceryStore.Core.DTOs.Product;

public record CreateProductDto(decimal CategoryId, decimal UnitId, string Name, string? Description, decimal Price, string? ImageUrl);
public sealed record UpdateProductDto(decimal CategoryId, decimal UnitId, string Name, string? Description, decimal Price, string? ImageUrl, bool IsActive)
    : CreateProductDto(CategoryId, UnitId, Name, Description, Price, ImageUrl);
public sealed record ProductFilterDto(decimal? CategoryId = null, string? Search = null, bool? IsActive = true);
public sealed record ProductResponseDto(decimal ProductId, decimal CategoryId, string CategoryName, decimal UnitId,
    string UnitName, string Name, string? Description, decimal Price, string? ImageUrl, bool IsActive,
    decimal AvailableQuantity, DateTime? NearestExpiryDate);
