using GroceryStore.Core.DTOs.Product;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class ProductService(IProductRepository repository) : IProductService
{
    public IReadOnlyList<ProductResponseDto> GetCatalog(ProductFilterDto filter) =>
        repository.GetCatalog(filter.CategoryId, filter.Search, filter.IsActive).Select(ToResponse).ToList();

    public ProductResponseDto GetById(decimal productId, bool includeInactive = false)
    {
        var product = repository.GetById(productId) ?? throw new KeyNotFoundException();
        if (!includeInactive && !product.IsActive)
            throw new InvalidOperationException("ERR_PRODUCT_INACTIVE");

        return ToResponse(product);
    }

    public decimal Create(CreateProductDto input) => repository.Create(ToProduct(input));

    public void Update(decimal productId, UpdateProductDto input)
    {
        var product = ToProduct(input);
        product.ProductId = productId;
        product.IsActive = input.IsActive;
        if (repository.Update(product) == 0)
            throw new KeyNotFoundException();
    }

    private static Product ToProduct(CreateProductDto input)
    {
        if (input.Price <= 0)
            throw new ArgumentException("ERR_INVALID_PRICE");

        return new Product
        {
            CategoryId = input.CategoryId,
            UnitId = input.UnitId,
            Name = input.Name.Trim(),
            Description = input.Description,
            Price = input.Price,
            ImageUrl = input.ImageUrl
        };
    }

    private static ProductResponseDto ToResponse(ProductCatalogEntry p) =>
        new(p.ProductId, p.CategoryId, p.CategoryName, p.UnitId, p.UnitName, p.Name, p.Description,
            p.Price, p.ImageUrl, p.IsActive, p.AvailableQuantity, p.NearestExpiryDate);
}
