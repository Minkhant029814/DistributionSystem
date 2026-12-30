namespace DistributionSystem.Application.Features.Customers.UpdateCustomer;

public sealed record UpdateCustomerCommand(
    long Id,
    string Name,
    string? PhoneNumber,
    string? Address,
    decimal CreditLimit
);