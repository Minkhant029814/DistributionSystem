
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Domain.Entities;

public class OrderStatusHistory
{
    public long Id { get; private set; }

    public long SalesOrderId { get; private set; }

    public OrderStatus Status { get; private set; }

    public string? Notes { get; private set; }

    public long? ChangedByUserId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private OrderStatusHistory() { }

    public OrderStatusHistory(
        long salesOrderId,
        OrderStatus status,
        long? changedByUserId = null,
        string? notes = null)
    {
        if (salesOrderId <= 0)
            throw new ArgumentException("Invalid sales order ID.");

        if (changedByUserId.HasValue && changedByUserId <= 0)
            throw new ArgumentException("Invalid user ID.");

        if (notes?.Length > 500)
            throw new ArgumentException("Notes are too long.");

        SalesOrderId = salesOrderId;
        Status = status;
        ChangedByUserId = changedByUserId;
        Notes = notes;
        CreatedAt = DateTime.UtcNow;
    }
}
