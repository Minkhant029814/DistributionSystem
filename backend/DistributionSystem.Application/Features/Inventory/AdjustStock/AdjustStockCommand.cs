namespace DistributionSystem.Application.Features.Inventory.AdjustStock;

public record AdjustStockCommand(
    long WarehouseId,
    long ProductId,
    decimal Quantity,
    string Notes);