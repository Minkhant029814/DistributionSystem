namespace DistributionSystem.Application.Features.Products.UpdateProduct;

public sealed record UpdateProductCommand(
    long Id,
    string Name,
    string? Description,
    decimal DefaultPrice,
    string Unit,
    decimal MinimumStockLevel
);