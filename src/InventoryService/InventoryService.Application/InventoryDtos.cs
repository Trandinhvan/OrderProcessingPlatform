namespace InventoryService.Application;

public sealed record InventoryResponse(
    Guid ProductId,
    int AvailableQuantity,
    int ReservedQuantity,
    DateTimeOffset UpdatedAt);

public sealed record CreateInventoryRequest(Guid ProductId, int AvailableQuantity);
public sealed record ReserveInventoryRequest(Guid ProductId, int Quantity);
public sealed record ReleaseInventoryRequest(Guid ProductId, int Quantity);
public sealed record UpdateStockRequest(int AvailableQuantity);
