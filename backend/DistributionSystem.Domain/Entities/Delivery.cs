
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Domain.Entities;

public class Delivery
{
    public long Id { get; private set; }

    public long SalesOrderId { get; private set; }

    public string DeliveryAddress { get; private set; } = string.Empty;

    public DeliveryStatus Status { get; private set; }

    public string? Notes { get; private set; }

    public DateTime? DeliveredAt { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Delivery() { }

    public Delivery(
        long salesOrderId,
        string deliveryAddress,
        string? notes = null)
    {
        if (salesOrderId <= 0)
            throw new ArgumentException("Invalid sales order ID.");

        if (string.IsNullOrWhiteSpace(deliveryAddress))
            throw new ArgumentException("Delivery address is required.");

        if (deliveryAddress.Length > 500)
            throw new ArgumentException("Delivery address is too long.");

        if (notes?.Length > 500)
            throw new ArgumentException("Notes are too long.");

        SalesOrderId = salesOrderId;
        DeliveryAddress = deliveryAddress.Trim();
        Notes = notes;
        Status = DeliveryStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void Assign()
    {
        if (Status != DeliveryStatus.Pending)
            throw new InvalidOperationException(
                "Only pending deliveries can be assigned.");

        Status = DeliveryStatus.Assigned;
    }

    public void StartTransit()
    {
        if (Status != DeliveryStatus.Assigned)
            throw new InvalidOperationException(
                "Delivery must be assigned before transit.");

        Status = DeliveryStatus.InTransit;
    }

    public void MarkDelivered()
    {
        if (Status != DeliveryStatus.InTransit)
            throw new InvalidOperationException(
                "Delivery must be in transit before completion.");

        Status = DeliveryStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
    }

    public void MarkFailed(string reason)
    {
        if (Status != DeliveryStatus.InTransit)
            throw new InvalidOperationException(
                "Only in-transit deliveries can fail.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Failure reason is required.");

        Notes = reason.Trim();
        Status = DeliveryStatus.Failed;
    }
}
