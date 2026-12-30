namespace DistributionSystem.Application.Features.Warehouses.CreateWarehouse;

public record CreateWarehouseCommand(
    string Code,
    string Name,
    string? Address
);