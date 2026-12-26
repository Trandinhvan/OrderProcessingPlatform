using OrderService.Domain;

namespace OrderService.Application;

public sealed record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice);

public sealed record CreateOrderRequest(IReadOnlyCollection<OrderItemDto> Items);

public sealed record UpdateOrderStatusRequest(OrderStatus Status);

public sealed record OrderResponse(
    Guid Id,
    OrderStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyCollection<OrderItemDto> Items);
