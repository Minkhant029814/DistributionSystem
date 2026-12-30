
namespace DistributionSystem.Domain.Entities;

public class Product
{
    public long Id { get; private set; }

    public string SKU { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public decimal DefaultPrice { get; private set; }

    public string Unit { get; private set; } = string.Empty;

    public decimal MinimumStockLevel { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    private Product() { }

    public Product(
     string sku,
     string name,
     string? description,
     decimal defaultPrice,
     string unit,
     decimal minimumStockLevel)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (defaultPrice < 0)
            throw new ArgumentException("Price cannot be negative.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Unit is required.");

        if (minimumStockLevel < 0)
            throw new ArgumentException("Minimum stock cannot be negative.");

        SKU = sku.Trim();
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        DefaultPrice = defaultPrice;
        Unit = unit.Trim();
        MinimumStockLevel = minimumStockLevel;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0)
            throw new ArgumentException("Price cannot be negative.");

        DefaultPrice = newPrice;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
    string name,
    string? description,
    string unit,
    decimal minimumStockLevel)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Product unit is required.");

        if (minimumStockLevel < 0)
            throw new ArgumentException("Minimum stock cannot be negative.");

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
        Unit = unit.Trim();
        MinimumStockLevel = minimumStockLevel;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
