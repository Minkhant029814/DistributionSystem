
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.UnitTests;

public class InventoryBalanceTests
{
    [Fact]
    public void Reserve_ShouldIncreaseReservedQuantity()
    {
        var inventory = new InventoryBalance(1, 1, 100);

        inventory.Reserve(30);

        Assert.Equal(100m, inventory.OnHandQuantity);
        Assert.Equal(30m, inventory.ReservedQuantity);
        Assert.Equal(70m, inventory.AvailableQuantity);
    }

    [Fact]
    public void Reserve_InsufficientStock_ShouldThrow()
    {
        var inventory = new InventoryBalance(1, 1, 100);

        Assert.Throws<InvalidOperationException>(
            () => inventory.Reserve(101));

        Assert.Equal(0m, inventory.ReservedQuantity);
        Assert.Equal(100m, inventory.AvailableQuantity);
    }

    [Fact]
    public void ReleaseReservation_ShouldRestoreAvailableStock()
    {
        var inventory = new InventoryBalance(1, 1, 100);

        inventory.Reserve(30);
        inventory.ReleaseReservation(30);

        Assert.Equal(0m, inventory.ReservedQuantity);
        Assert.Equal(100m, inventory.AvailableQuantity);
    }

    [Fact]
    public void Dispatch_ShouldReduceOnHandAndReserved()
    {
        var inventory = new InventoryBalance(1, 1, 100);

        inventory.Reserve(30);
        inventory.Dispatch(30);

        Assert.Equal(70m, inventory.OnHandQuantity);
        Assert.Equal(0m, inventory.ReservedQuantity);
        Assert.Equal(70m, inventory.AvailableQuantity);
    }

    [Fact]
    public void Dispatch_MoreThanReserved_ShouldThrow()
    {
        var inventory = new InventoryBalance(1, 1, 100);

        inventory.Reserve(20);

        Assert.Throws<InvalidOperationException>(
            () => inventory.Dispatch(30));

        Assert.Equal(100m, inventory.OnHandQuantity);
        Assert.Equal(20m, inventory.ReservedQuantity);
    }

    [Fact]
    public void AddStock_ShouldIncreaseOnHandQuantity()
    {
        var inventory = new InventoryBalance(1, 1, 100);

        inventory.AddStock(50);

        Assert.Equal(150m, inventory.OnHandQuantity);
        Assert.Equal(150m, inventory.AvailableQuantity);
    }
}
