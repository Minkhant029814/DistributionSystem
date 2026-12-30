namespace DistributionSystem.API.Contracts.Responses;

public record SalesOrderItemResponse(
    long ProductId,
    decimal Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public record SalesOrderDetailResponse(
    long Id,
    string OrderNumber,
    long CustomerId,
    long WarehouseId,
    DateTime OrderDate,
    DateTime? DueDate,
    string Status,
    decimal TotalAmount,
    List<SalesOrderItemResponse> Items);