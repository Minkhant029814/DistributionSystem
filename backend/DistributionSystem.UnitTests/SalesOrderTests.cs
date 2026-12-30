
using DistributionSystem.Domain.Entities;
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.UnitTests;

public class SalesOrderTests
{
    private static SalesOrder CreateOrder()
    {
        var items = new[]
        {
            new SalesOrderItem(1, 2, 10000m),
            new SalesOrderItem(2, 3, 5000m)
        };

        return new SalesOrder(
            "ORD-001",
            1,
            1,
            items,
            OrderPaymentType.Credit,
            DateTime.UtcNow.AddDays(30));
    }

    [Fact]
    public void CreateOrder_ShouldCalculateTotalAmount()
    {
        var order = CreateOrder();

        Assert.Equal(35000m, order.TotalAmount);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void Confirm_DraftOrder_ShouldChangeStatus()
    {
        var order = CreateOrder();

        order.Confirm();

        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void Confirm_AlreadyConfirmedOrder_ShouldThrow()
    {
        var order = CreateOrder();

        order.Confirm();

        Assert.Throws<InvalidOperationException>(
            () => order.Confirm());
    }

    [Fact]
    public void Cancel_DispatchedOrder_ShouldThrow()
    {
        var order = CreateOrder();

        order.Confirm();
        order.Dispatch();

        Assert.Throws<InvalidOperationException>(
            () => order.Cancel());
    }
}
