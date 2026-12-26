using OrderService.Domain;

namespace OrderService.Application;

public sealed class OrderUseCases
{
    private readonly IOrderRepository _repository;

    public OrderUseCases(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Items is null || request.Items.Count == 0)
            throw new ArgumentException("An order must contain at least one item.");

        var items = request.Items
            .Select(item => new OrderItem(item.ProductId, item.Quantity, item.UnitPrice))
            .ToArray();

        var order = Order.Create(items);
        await _repository.AddAsync(order, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(order);
    }

    public async Task<OrderResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{id}' was not found.");

        return Map(order);
    }

    public async Task<IReadOnlyCollection<OrderResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _repository.GetAllAsync(cancellationToken);
        return orders.Select(Map).ToArray();
    }

    public async Task<OrderResponse> UpdateStatusAsync(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{id}' was not found.");

        order.ChangeStatus(request.Status);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(order);
    }

    private static OrderResponse Map(Order order) => new(
        order.Id,
        order.Status,
        order.CreatedAt,
        order.UpdatedAt,
        order.Items.Select(item => new OrderItemDto(item.ProductId, item.Quantity, item.UnitPrice)).ToArray());
}
