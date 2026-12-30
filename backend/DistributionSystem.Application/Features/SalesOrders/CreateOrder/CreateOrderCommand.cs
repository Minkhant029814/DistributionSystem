using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Application.Features.SalesOrders.CreateOrder;

public record CreateOrderItemCommand(
    long ProductId,
    decimal Quantity);

public record CreateOrderCommand(
    long CustomerId,
    long WarehouseId,
    DateTime? DueDate,
    OrderPaymentType PaymentType,
    List<CreateOrderItemCommand> Items);