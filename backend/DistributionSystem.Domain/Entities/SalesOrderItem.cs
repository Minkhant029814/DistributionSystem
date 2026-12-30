
namespace DistributionSystem.Domain.Entities;

public class SalesOrderItem
{
    public long Id { get; private set; }

    public long ProductId { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal LineTotal { get; private set; }

    private SalesOrderItem() { }

    public SalesOrderItem(
        long productId,
        decimal quantity,
        decimal unitPrice)
    {
        if (productId <= 0)
            throw new ArgumentException("Invalid product ID.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.");

        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;

        LineTotal = decimal.Round(
            quantity * unitPrice,
            2,
            MidpointRounding.AwayFromZero);
    }
}
