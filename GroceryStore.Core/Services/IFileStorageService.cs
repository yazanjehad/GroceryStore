namespace GroceryStore.Core.Services;

public sealed record SavedFileResult(string RelativeUrl, string FileName);

public interface IFileStorageService
{
    Task<SavedFileResult> SaveProductImageAsync(Stream content, string fileName, CancellationToken ct = default);
    Task DeleteIfLocalProductImageAsync(string? imageUrl, CancellationToken ct = default);
}