
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Domain.Entities;

public class InventoryTransaction
{
    public long Id { get; private set; }

    public long WarehouseId { get; private set; }

    public long ProductId { get; private set; }

    public long? SalesOrderId { get; private set; }

    public InventoryTransactionType TransactionType
    {
        get;
        private set;
    }

    // Positive quantity means the amount affected.
    public decimal Quantity { get; private set; }

    public string? ReferenceNumber { get; private set; }

    public string? Notes { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private InventoryTransaction() { }

    public InventoryTransaction(
        long warehouseId,
        long productId,
        InventoryTransactionType transactionType,
        decimal quantity,
        long? salesOrderId = null,
        string? referenceNumber = null,
        string? notes = null)
    {
        if (warehouseId <= 0 || productId <= 0)
            throw new ArgumentException("Invalid inventory reference.");

        if (quantity <= 0)
            throw new ArgumentException(
                "Transaction quantity must be greater than zero.");

        if (salesOrderId.HasValue && salesOrderId.Value <= 0)
            throw new ArgumentException("Invalid sales order ID.");

        if (!Enum.IsDefined(transactionType))
            throw new ArgumentException("Invalid transaction type.");

        WarehouseId = warehouseId;
        ProductId = productId;
        TransactionType = transactionType;
        Quantity = quantity;
        SalesOrderId = salesOrderId;
        ReferenceNumber = referenceNumber;
        Notes = notes;
        CreatedAt = DateTime.UtcNow;
    }
}
