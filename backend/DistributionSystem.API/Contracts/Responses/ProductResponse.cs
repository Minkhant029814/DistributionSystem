
namespace DistributionSystem.API.Contracts.Responses;

public sealed record ProductResponse(
    long Id,
    string SKU,
    string Name,
    string? Description,
    decimal DefaultPrice,
    string Unit,
    decimal MinimumStockLevel,
    bool IsActive,
    DateTime CreatedAt
);
