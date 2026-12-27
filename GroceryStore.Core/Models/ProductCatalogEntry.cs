namespace GroceryStore.Core.Models;

public sealed record ProductCatalogEntry(
    decimal ProductId,
    decimal CategoryId,
    string CategoryName,
    decimal UnitId,
    string UnitName,
    string Name,
    string? Description,
    decimal Price,
    string? ImageUrl,
    bool IsActive,
    decimal AvailableQuantity,
    DateTime? NearestExpiryDate);
