namespace GroceryStore.Core.Common;

public class ApiResponse<T>
{
    public bool Success { get; init; }
    public string MessageKey { get; init; } = string.Empty;
    public string? Message { get; init; }
    public T? Data { get; init; }
    public IDictionary<string, string[]>? Errors { get; init; }

    public static ApiResponse<T> Ok(T? data, string messageKey = "common.success", string? message = null) =>
        new()
        {
            Success = true,
            MessageKey = messageKey,
            Message = message,
            Data = data
        };

    public static ApiResponse<T> Fail(
        string messageKey,
        string? message = null,
        IDictionary<string, string[]>? errors = null) =>
        new()
        {
            Success = false,
            MessageKey = messageKey,
            Message = message,
            Errors = errors
        };
}