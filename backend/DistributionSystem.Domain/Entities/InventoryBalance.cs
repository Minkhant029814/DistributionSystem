
namespace DistributionSystem.Domain.Entities;

public class InventoryBalance
{
    public long Id { get; private set; }

    public long WarehouseId { get; private set; }

    public long ProductId { get; private set; }

    public decimal OnHandQuantity { get; private set; }

    public decimal ReservedQuantity { get; private set; }

    public decimal AvailableQuantity =>
        OnHandQuantity - ReservedQuantity;

    public DateTime UpdatedAt { get; private set; }

    private InventoryBalance() { }

    public InventoryBalance(
        long warehouseId,
        long productId,
        decimal initialQuantity = 0)
    {
        if (warehouseId <= 0)
            throw new ArgumentException("Invalid warehouse ID.");

        if (productId <= 0)
            throw new ArgumentException("Invalid product ID.");

        if (initialQuantity < 0)
            throw new ArgumentException(
                "Initial quantity cannot be negative.");

        WarehouseId = warehouseId;
        ProductId = productId;
        OnHandQuantity = initialQuantity;
        ReservedQuantity = 0;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reserve(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException(
                "Reservation quantity must be greater than zero.");

        if (quantity > AvailableQuantity)
            throw new InvalidOperationException(
                "Insufficient available stock.");

        ReservedQuantity += quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReleaseReservation(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException(
                "Release quantity must be greater than zero.");

        if (quantity > ReservedQuantity)
            throw new InvalidOperationException(
                "Release quantity exceeds reserved stock.");

        ReservedQuantity -= quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Dispatch(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException(
                "Dispatch quantity must be greater than zero.");

        if (quantity > ReservedQuantity)
            throw new InvalidOperationException(
                "Dispatch quantity exceeds reserved stock.");

        if (quantity > OnHandQuantity)
            throw new InvalidOperationException(
                "Insufficient physical stock.");

        OnHandQuantity -= quantity;
        ReservedQuantity -= quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddStock(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException(
                "Stock-in quantity must be greater than zero.");

        OnHandQuantity += quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AdjustStock(decimal quantity)
    {
        if (quantity == 0)
            throw new ArgumentException("Adjustment quantity cannot be zero.");

        var newQuantity = OnHandQuantity + quantity;

        if (newQuantity < ReservedQuantity)
            throw new InvalidOperationException(
                "Adjustment cannot reduce stock below reserved quantity.");

        OnHandQuantity = newQuantity;
        UpdatedAt = DateTime.UtcNow;
    }
}
