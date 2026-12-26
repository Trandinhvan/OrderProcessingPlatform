using InventoryService.Domain;

namespace InventoryService.UnitTests;

public sealed class InventoryDomainTests
{
    [Fact]
    public void Reserve_ShouldMoveQuantityToReserved()
    {
        var item = new InventoryItem(Guid.NewGuid(), 10);

        item.Reserve(3);

        Assert.Equal(7, item.AvailableQuantity);
        Assert.Equal(3, item.ReservedQuantity);
    }

    [Fact]
    public void Reserve_ShouldRejectInsufficientStock()
    {
        var item = new InventoryItem(Guid.NewGuid(), 2);

        Assert.Throws<InvalidOperationException>(() => item.Reserve(3));
    }

    [Fact]
    public void Release_ShouldMoveReservedBackToAvailable()
    {
        var item = new InventoryItem(Guid.NewGuid(), 10);
        item.Reserve(4);

        item.Release(2);

        Assert.Equal(8, item.AvailableQuantity);
        Assert.Equal(2, item.ReservedQuantity);
    }
}
