namespace InventoryService.Domain;

public sealed class InventoryItem
{
    private InventoryItem() { }

    public InventoryItem(Guid productId, int availableQuantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product id is required.", nameof(productId));
        if (availableQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(availableQuantity), "Available quantity cannot be negative.");

        ProductId = productId;
        AvailableQuantity = availableQuantity;
        ReservedQuantity = 0;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Guid ProductId { get; private set; }
    public int AvailableQuantity { get; private set; }
    public int ReservedQuantity { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void Reserve(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        if (AvailableQuantity < quantity)
            throw new InvalidOperationException($"Insufficient stock for product '{ProductId}'.");

        AvailableQuantity -= quantity;
        ReservedQuantity += quantity;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Release(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        if (ReservedQuantity < quantity)
            throw new InvalidOperationException($"Reserved quantity is insufficient for product '{ProductId}'.");

        ReservedQuantity -= quantity;
        AvailableQuantity += quantity;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateStock(int availableQuantity)
    {
        if (availableQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(availableQuantity), "Available quantity cannot be negative.");

        AvailableQuantity = availableQuantity;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
