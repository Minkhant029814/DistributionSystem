namespace DistributionSystem.Application.Features.Inventory.StockIn;

public record StockInCommand(
    long WarehouseId,
    long ProductId,
    decimal Quantity,
    string? Notes);