namespace OrderService.Domain;

public sealed class Order
{
    private readonly List<OrderItem> _items = new();

    private Order() { }

    private Order(Guid id, IReadOnlyCollection<OrderItem> items, DateTimeOffset createdAt)
    {
        Id = id;
        Status = OrderStatus.Pending;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
        _items.AddRange(items);
    }

    public Guid Id { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public static Order Create(IReadOnlyCollection<OrderItem> items, DateTimeOffset? now = null)
    {
        if (items.Count == 0)
            throw new ArgumentException("An order must contain at least one item.", nameof(items));

        var createdAt = now ?? DateTimeOffset.UtcNow;
        return new Order(Guid.NewGuid(), items, createdAt);
    }

    public void ChangeStatus(OrderStatus status)
    {
        if (Status == OrderStatus.Completed || Status == OrderStatus.Cancelled)
            throw new InvalidOperationException($"Order in {Status} status cannot change status.");

        Status = status;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
