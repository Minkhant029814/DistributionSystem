namespace DistributionSystem.Application.Features.Customers.GetCustomers;

public sealed record CustomerQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    bool? IsActive = true
);