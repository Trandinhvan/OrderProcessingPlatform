using OrderService.Domain;

namespace OrderService.UnitTests;

public sealed class OrderDomainTests
{
    [Fact]
    public void Create_ShouldUsePendingStatus()
    {
        var item = new OrderItem(Guid.NewGuid(), 2, 100m);

        var order = Order.Create(new[] { item });

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Single(order.Items);
    }

    [Fact]
    public void Create_ShouldRejectEmptyItems()
    {
        Assert.Throws<ArgumentException>(() => Order.Create(Array.Empty<OrderItem>()));
    }

    [Fact]
    public void ChangeStatus_ShouldRejectCompletedOrder()
    {
        var order = Order.Create(new[] { new OrderItem(Guid.NewGuid(), 1, 50m) });
        order.ChangeStatus(OrderStatus.Completed);

        Assert.Throws<InvalidOperationException>(() => order.ChangeStatus(OrderStatus.Processing));
    }
}
