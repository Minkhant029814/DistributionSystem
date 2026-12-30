using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Domain.Entities;

public class Payment
{
    public long Id { get; private set; }

    public long CustomerId { get; private set; }

    public long? CreatedByUserId { get; private set; }

    public decimal Amount { get; private set; }

    public PaymentMethod Method { get; private set; }

    public PaymentStatus Status { get; private set; }

    public string? ReferenceNumber { get; private set; }

    public DateTime PaymentDate { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private readonly List<PaymentAllocation> _allocations = [];

    public IReadOnlyCollection<PaymentAllocation> Allocations
        => _allocations.AsReadOnly();

    private Payment() { }

    public Payment(
        long customerId,
        long createdByUserId,
        decimal amount,
        PaymentMethod method,
        DateTime paymentDate,
        string? referenceNumber = null)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        if (createdByUserId <= 0)
            throw new ArgumentException("Invalid creating user ID.");

        if (amount <= 0)
            throw new ArgumentException(
                "Payment amount must be greater than zero.");

        if (!string.IsNullOrWhiteSpace(referenceNumber)
            && referenceNumber.Length > 100)
            throw new ArgumentException(
                "Reference number is too long.");

        CustomerId = customerId;
        CreatedByUserId = createdByUserId;
        Amount = decimal.Round(
            amount, 2, MidpointRounding.AwayFromZero);

        Method = method;
        Status = PaymentStatus.Completed;
        PaymentDate = paymentDate;
        ReferenceNumber = referenceNumber;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddAllocation(PaymentAllocation allocation)
    {
        ArgumentNullException.ThrowIfNull(allocation);

        if (_allocations.Any(x =>
            x.SalesOrderId == allocation.SalesOrderId))
        {
            throw new InvalidOperationException(
                "This order is already allocated in this payment.");
        }

        var allocatedAmount = _allocations.Sum(x => x.Amount);

        if (allocatedAmount + allocation.Amount > Amount)
        {
            throw new InvalidOperationException(
                "Allocation amount cannot exceed payment amount.");
        }

        _allocations.Add(allocation);
    }
}