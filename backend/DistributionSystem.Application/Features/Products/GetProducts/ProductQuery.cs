namespace DistributionSystem.Application.Features.Products.GetProducts;

public sealed record ProductQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    bool? IsActive = true
);