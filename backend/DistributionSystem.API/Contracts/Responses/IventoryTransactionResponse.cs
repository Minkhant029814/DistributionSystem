using DistributionSystem.Domain.Enums;

namespace DistributionSystem.API.Contracts.Responses;

public record InventoryTransactionResponse(
    long Id,
    long WarehouseId,
    long ProductId,
    long? SalesOrderId,
    InventoryTransactionType TransactionType,
    decimal Quantity,
    string? ReferenceNumber,
    string? Notes,
    DateTime CreatedAt);