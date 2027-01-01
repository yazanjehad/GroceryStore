using FluentValidation;
using GroceryStore.Core.DTOs.Product;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class ProductService(
    IProductRepository repository,
    IValidator<CreateProductDto> createValidator,
    IValidator<UpdateProductDto> updateValidator,
    IValidator<ProductFilterDto> filterValidator) : IProductService
{
    public IReadOnlyList<ProductResponseDto> GetCatalog(ProductFilterDto filter)
    {
        filterValidator.ValidateAndThrow(filter);

        var search = string.IsNullOrWhiteSpace(filter.Search) ? null : filter.Search.Trim();
        return repository.GetCatalog(filter.CategoryId, search, filter.IsActive)
            .Select(ToResponse)
            .ToList();
    }

    public ProductResponseDto GetById(decimal productId, bool includeInactive = false)
    {
        if (productId <= 0)
            throw new ArgumentOutOfRangeException(nameof(productId), "common.validation_failed");

        var product = repository.GetById(productId)
            ?? throw new KeyNotFoundException("common.not_found");

        if (!includeInactive && !product.IsActive)
            throw new InvalidOperationException("errors.ERR_PRODUCT_INACTIVE");

        return ToResponse(product);
    }

    public decimal Create(CreateProductDto input)
    {
        createValidator.ValidateAndThrow(input);
        return repository.Create(ToProduct(input));
    }

    public void Update(decimal productId, UpdateProductDto input)
    {
        if (productId <= 0)
            throw new ArgumentOutOfRangeException(nameof(productId), "common.validation_failed");

        updateValidator.ValidateAndThrow(input);

        var product = ToProduct(input);
        product.ProductId = productId;
        product.IsActive = input.IsActive;

        if (repository.Update(product) == 0)
            throw new KeyNotFoundException("common.not_found");
    }

    private static Product ToProduct(CreateProductDto input) => new()
    {
        CategoryId = input.CategoryId,
        UnitId = input.UnitId,
        Name = input.Name.Trim(),
        Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim(),
        Price = input.Price,
        ImageUrl = string.IsNullOrWhiteSpace(input.ImageUrl) ? null : input.ImageUrl.Trim()
    };

    private static ProductResponseDto ToResponse(ProductCatalogEntry p) => new(
        p.ProductId,
        p.CategoryId,
        p.CategoryName,
        p.UnitId,
        p.UnitName,
        p.Name,
        p.Description,
        p.Price,
        p.ImageUrl,
        p.IsActive,
        p.AvailableQuantity,
        p.NearestExpiryDate);
}