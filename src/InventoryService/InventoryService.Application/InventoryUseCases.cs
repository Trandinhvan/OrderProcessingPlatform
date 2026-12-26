using InventoryService.Domain;

namespace InventoryService.Application;

public sealed class InventoryUseCases
{
    private readonly IInventoryRepository _repository;

    public InventoryUseCases(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<InventoryResponse> CreateAsync(CreateInventoryRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByProductIdAsync(request.ProductId, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException($"Inventory for product '{request.ProductId}' already exists.");

        var item = new InventoryItem(request.ProductId, request.AvailableQuantity);
        await _repository.AddAsync(item, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(item);
    }

    public async Task<InventoryResponse> GetAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByProductIdAsync(productId, cancellationToken)
            ?? throw new KeyNotFoundException($"Inventory for product '{productId}' was not found.");

        return Map(item);
    }

    public async Task<InventoryResponse> ReserveAsync(ReserveInventoryRequest request, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByProductIdAsync(request.ProductId, cancellationToken)
            ?? throw new KeyNotFoundException($"Inventory for product '{request.ProductId}' was not found.");

        item.Reserve(request.Quantity);
        await _repository.SaveChangesAsync(cancellationToken);
        return Map(item);
    }

    public async Task<InventoryResponse> ReleaseAsync(ReleaseInventoryRequest request, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByProductIdAsync(request.ProductId, cancellationToken)
            ?? throw new KeyNotFoundException($"Inventory for product '{request.ProductId}' was not found.");

        item.Release(request.Quantity);
        await _repository.SaveChangesAsync(cancellationToken);
        return Map(item);
    }

    public async Task<InventoryResponse> UpdateStockAsync(Guid productId, UpdateStockRequest request, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByProductIdAsync(productId, cancellationToken)
            ?? throw new KeyNotFoundException($"Inventory for product '{productId}' was not found.");

        item.UpdateStock(request.AvailableQuantity);
        await _repository.SaveChangesAsync(cancellationToken);
        return Map(item);
    }

    private static InventoryResponse Map(InventoryItem item) => new(
        item.ProductId,
        item.AvailableQuantity,
        item.ReservedQuantity,
        item.UpdatedAt);
}
