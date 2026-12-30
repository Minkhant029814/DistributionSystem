namespace DistributionSystem.API.Contracts.Responses;

public record SalesOrderResponse(
    long Id,
    string OrderNumber,
    long CustomerId,
    long WarehouseId,
    DateTime OrderDate,
    DateTime? DueDate,
    string Status,
    decimal TotalAmount);