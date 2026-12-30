namespace DistributionSystem.Domain.Entities;

public class PaymentAllocation
{
    public long Id { get; private set; }

    public long PaymentId { get; private set; }

    public long SalesOrderId { get; private set; }

    public decimal Amount { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private PaymentAllocation() { }

    public PaymentAllocation(
        long salesOrderId,
        decimal amount)
    {
        if (salesOrderId <= 0)
            throw new ArgumentException("Invalid sales order ID.");

        if (amount <= 0)
            throw new ArgumentException(
                "Allocation amount must be greater than zero.");

        SalesOrderId = salesOrderId;
        Amount = decimal.Round(
            amount, 2, MidpointRounding.AwayFromZero);

        CreatedAt = DateTime.UtcNow;
    }
}