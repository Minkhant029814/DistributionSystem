
namespace DistributionSystem.Domain.Entities;

public class CustomerProductPrice
{
    public long Id { get; private set; }

    public long CustomerId { get; private set; }

    public long ProductId { get; private set; }

    public decimal UnitPrice { get; private set; }

    public DateTime EffectiveFrom { get; private set; }

    public DateTime? EffectiveTo { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private CustomerProductPrice() { }

    public CustomerProductPrice(
        long customerId,
        long productId,
        decimal unitPrice,
        DateTime effectiveFrom)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        if (productId <= 0)
            throw new ArgumentException("Invalid product ID.");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.");

        CustomerId = customerId;
        ProductId = productId;
        UnitPrice = unitPrice;
        EffectiveFrom = effectiveFrom;
        CreatedAt = DateTime.UtcNow;
    }

    public void EndPricing(DateTime effectiveTo)
    {
        if (effectiveTo <= EffectiveFrom)
            throw new ArgumentException("Invalid effective date.");

        if (EffectiveTo.HasValue)
            throw new InvalidOperationException("Pricing already ended.");

        EffectiveTo = effectiveTo;
    }

    public bool IsEffectiveAt(DateTime date)
    {
        return date >= EffectiveFrom &&
               (!EffectiveTo.HasValue || date < EffectiveTo.Value);
    }
}
