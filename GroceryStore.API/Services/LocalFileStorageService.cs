using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Hosting;

namespace GroceryStore.Infra.Services;

public sealed class LocalFileStorageService(IWebHostEnvironment env) : IFileStorageService
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private const string ProductsPrefix = "/uploads/products/";
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    public async Task<SavedFileResult> SaveProductImageAsync(Stream content, string fileName, CancellationToken ct = default)
    {
        if (content is null || content.Length == 0)
            throw new ArgumentException("validation.image_required");

        if (content.Length > MaxBytes)
            throw new ArgumentException("validation.image_too_large");

        var ext = Path.GetExtension(Path.GetFileName(fileName));
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            throw new ArgumentException("validation.image_invalid_type");

        var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        var folder = Path.Combine(webRoot, "uploads", "products");
        Directory.CreateDirectory(folder);

        var newName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(folder, newName);

        content.Position = 0;
        await using var fs = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fs, ct);

        return new SavedFileResult($"{ProductsPrefix}{newName}", newName);
    }

    public Task DeleteIfLocalProductImageAsync(string? imageUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return Task.CompletedTask;

        var normalized = imageUrl.Trim();
        if (!normalized.StartsWith(ProductsPrefix, StringComparison.OrdinalIgnoreCase))
            return Task.CompletedTask;

        var safeName = Path.GetFileName(normalized[ProductsPrefix.Length..]);
        if (string.IsNullOrWhiteSpace(safeName))
            return Task.CompletedTask;

        var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        var fullPath = Path.Combine(webRoot, "uploads", "products", safeName);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}