namespace GroceryStore.Core.DTOs.InventoryBatch;

public sealed record CreateInventoryBatchDto(
    decimal ProductId,
    string BatchCode,
    decimal Quantity,
    DateTime? ExpiryDate);

public sealed record UpdateInventoryBatchDto(
    decimal Quantity,
    DateTime? ExpiryDate);

public sealed record InventoryBatchResponseDto(
    decimal BatchId,
    decimal ProductId,
    string BatchCode,
    decimal Quantity,
    DateTime? ExpiryDate,
    DateTime ReceivedAt,
    bool IsExpired,
    decimal AvailableQuantity);