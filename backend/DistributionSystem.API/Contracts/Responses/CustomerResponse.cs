namespace DistributionSystem.API.Contracts.Responses;

public sealed record CustomerResponse(
    long Id,
    string CustomerCode,
    string Name,
    string? PhoneNumber,
    string? Address,
    decimal CreditLimit,
    bool IsActive,
    DateTime CreatedAt
);