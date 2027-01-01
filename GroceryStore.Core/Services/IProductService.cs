using GroceryStore.Core.DTOs.Product;

namespace GroceryStore.Core.Services;

public interface IProductService
{
    IReadOnlyList<ProductResponseDto> GetCatalog(ProductFilterDto filter);
    ProductResponseDto GetById(decimal productId, bool includeInactive = false);
    decimal Create(CreateProductDto input);
    void Update(decimal productId, UpdateProductDto input);
}
