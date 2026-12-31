using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface IProductRepository
{
    IReadOnlyList<ProductCatalogEntry> GetCatalog(decimal? categoryId = null, string? search = null, bool? isActive = true);
    ProductCatalogEntry? GetById(decimal productId);
    decimal Create(Product product);
    int Update(Product product);
}
