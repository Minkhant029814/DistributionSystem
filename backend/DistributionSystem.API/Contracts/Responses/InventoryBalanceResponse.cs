namespace DistributionSystem.API.Contracts.Responses;

public record InventoryBalanceResponse(
    long WarehouseId,
    long ProductId,
    decimal OnHandQuantity,
    decimal ReservedQuantity,
    decimal AvailableQuantity,
    DateTime UpdatedAt);