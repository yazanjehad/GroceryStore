using GroceryStore.Core.Common;
using GroceryStore.Core.DTOs.Product;
using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppRoles = GroceryStore.Core.Constants.Roles;

namespace GroceryStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(
    IProductService productService,
    IFileStorageService fileStorage,
    ILocalizationService localization) : ControllerBase
{
    /// <summary>Get product catalog with optional filtering (Public sees active items only).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProductResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public ActionResult<ApiResponse<IReadOnlyList<ProductResponseDto>>> GetCatalog(
        [FromQuery] decimal? categoryId = null,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = true)
    {
        var isAdmin = User.IsInRole(AppRoles.Admin);
        var effectiveIsActive = isAdmin ? isActive : true;

        var filter = new ProductFilterDto(categoryId, search, effectiveIsActive);
        var items = productService.GetCatalog(filter);

        return Ok(ApiResponse<IReadOnlyList<ProductResponseDto>>.Ok(items));
    }

    /// <summary>Get a product by ID (Public sees active items only).</summary>
    [HttpGet("{id:decimal}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<ProductResponseDto>> GetById(
        [FromRoute] decimal id,
        [FromQuery] bool includeInactive = false)
    {
        var canViewInactive = includeInactive && User.IsInRole(AppRoles.Admin);
        var item = productService.GetById(id, canViewInactive);

        return Ok(ApiResponse<ProductResponseDto>.Ok(item));
    }

    /// <summary>Upload a product image (Admin only).</summary>
    [HttpPost("image")]
    [Authorize(Roles = AppRoles.Admin)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<SavedFileResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<SavedFileResult>>> UploadImage(
        IFormFile file,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(ApiResponse<object>.Fail(
                "validation.image_required",
                localization.GetMessage("validation.image_required")));
        }

        await using var stream = file.OpenReadStream();
        var saved = await fileStorage.SaveProductImageAsync(stream, file.FileName, ct);

        var response = ApiResponse<SavedFileResult>.Ok(
            data: saved,
            messageKey: "common.uploaded",
            message: localization.GetMessage("common.uploaded"));

        return Ok(response);
    }

    /// <summary>Create a new product (Admin only).</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public ActionResult<ApiResponse<decimal>> Create([FromBody] CreateProductDto input)
    {
        var createdId = productService.Create(input);

        var response = ApiResponse<decimal>.Ok(
            data: createdId,
            messageKey: "common.created",
            message: localization.GetMessage("common.created"));

        return CreatedAtAction(nameof(GetById), new { id = createdId }, response);
    }

    /// <summary>Update an existing product (Admin only).</summary>
    [HttpPut("{id:decimal}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Update(
        [FromRoute] decimal id,
        [FromBody] UpdateProductDto input,
        CancellationToken ct)
    {
        var existing = productService.GetById(id, includeInactive: true);

        productService.Update(id, input);

        if (!string.Equals(existing.ImageUrl, input.ImageUrl, StringComparison.OrdinalIgnoreCase))
        {
            await fileStorage.DeleteIfLocalProductImageAsync(existing.ImageUrl, ct);
        }

        var response = ApiResponse<object>.Ok(
            data: null,
            messageKey: "common.updated",
            message: localization.GetMessage("common.updated"));

        return Ok(response);
    }

    /// <summary>Upload and replace a product's image (Admin only).</summary>
    [HttpPut("{id:decimal}/image")]
    [Authorize(Roles = AppRoles.Admin)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> UpdateImage(
        [FromRoute] decimal id,
        IFormFile file,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(ApiResponse<object>.Fail(
                messageKey: "validation.image_required",
                message: localization.GetMessage("validation.image_required")));
        }

        // 1. تأكد أن المنتج موجود (يرمي KeyNotFoundException -> 404 عبر GlobalExceptionMiddleware)
        var existing = productService.GetById(id, includeInactive: true);

        // 2. احفظ الصورة الجديدة محلياً
        await using var stream = file.OpenReadStream();
        var saved = await fileStorage.SaveProductImageAsync(stream, file.FileName, ct);

        // 3. حدّث ImageUrl للمنتج مع الحفاظ على باقي الحقول
        var updateDto = new UpdateProductDto(
            existing.CategoryId,
            existing.UnitId,
            existing.Name,
            existing.Description,
            existing.Price,
            saved.RelativeUrl,
            existing.IsActive);

        try
        {
            productService.Update(id, updateDto);
        }
        catch
        {
            // لو فشل التحديث في الـ DB، امسح الملف الجديد حتى لا يبقى ملف يتيم
            await fileStorage.DeleteIfLocalProductImageAsync(saved.RelativeUrl, ct);
            throw;
        }

        // 4. احذف الصورة المحلية القديمة إذا كانت مختلفة
        if (!string.Equals(existing.ImageUrl, saved.RelativeUrl, StringComparison.OrdinalIgnoreCase))
        {
            await fileStorage.DeleteIfLocalProductImageAsync(existing.ImageUrl, ct);
        }

        var updated = productService.GetById(id, includeInactive: true);

        var response = ApiResponse<ProductResponseDto>.Ok(
            data: updated,
            messageKey: "common.updated",
            message: localization.GetMessage("common.updated"));

        return Ok(response);
    }
}