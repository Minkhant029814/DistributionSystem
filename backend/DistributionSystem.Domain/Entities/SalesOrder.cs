
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Domain.Entities;

public class SalesOrder
{
    private readonly List<SalesOrderItem> _items = [];

    public long Id { get; private set; }

    public string OrderNumber { get; private set; } = string.Empty;

    public long CustomerId { get; private set; }

    public long WarehouseId { get; private set; }

    public DateTime OrderDate { get; private set; }

    public DateTime? DueDate { get; private set; }

    public OrderStatus Status { get; private set; }

    public OrderPaymentType paymentType { get; private set; }

    public decimal TotalAmount { get; private set; }

    public IReadOnlyCollection<SalesOrderItem> Items => _items.AsReadOnly();

    public DateTime CreatedAt { get; private set; }

    private SalesOrder() { }

    public SalesOrder(
        string orderNumber,
        long customerId,
        long warehouseId,
        IEnumerable<SalesOrderItem> items,
        OrderPaymentType paymentType,
        DateTime? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(orderNumber))
            throw new ArgumentException("Order number is required.");

        if (customerId <= 0 || warehouseId <= 0)
            throw new ArgumentException("Invalid customer or warehouse.");

        ArgumentNullException.ThrowIfNull(items);

        var orderItems = items.ToList();

        if (orderItems.Count == 0)
            throw new ArgumentException("Order must contain at least one item.");

        if (orderItems.Any(item => item is null))
            throw new ArgumentException("Order contains an invalid item.");

        if (paymentType == OrderPaymentType.Credit && dueDate is null)
            throw new ArgumentException("Due date is required for credit orders");
        OrderNumber = orderNumber.Trim();
        CustomerId = customerId;
        WarehouseId = warehouseId;

        _items.AddRange(orderItems);

        TotalAmount = _items.Sum(item => item.LineTotal);

        OrderDate = DateTime.UtcNow;
        DueDate = dueDate;
        Status = OrderStatus.Draft;
        CreatedAt = DateTime.UtcNow;


    }

    public void Confirm()
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException(
                "Only draft orders can be confirmed.");

        Status = OrderStatus.Confirmed;
    }

    public void Dispatch()
    {
        if (Status != OrderStatus.Confirmed)
            throw new InvalidOperationException(
                "Only confirmed orders can be dispatched.");

        Status = OrderStatus.Dispatched;
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Dispatched)
            throw new InvalidOperationException(
                "Only dispatched orders can be delivered.");

        Status = OrderStatus.Delivered;
    }

    public void Cancel()
    {
        if (Status != OrderStatus.Draft &&
            Status != OrderStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "This order cannot be cancelled.");
        }

        Status = OrderStatus.Cancelled;
    }
}
