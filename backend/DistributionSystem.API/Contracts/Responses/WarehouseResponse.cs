namespace DistributionSystem.API.Contracts.Responses;

public record WarehouseResponse(
    long Id,
    string Code,
    string Name,
    string? Address,
    bool IsActive,
    DateTime CreatedAt);