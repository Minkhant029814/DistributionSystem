
namespace DistributionSystem.Application.Features.Products.CreateProduct;

public sealed record CreateProductCommand(
    string SKU,
    string Name,
    string? Description,
    decimal DefaultPrice,
    string Unit,
    decimal MinimumStockLevel
);
