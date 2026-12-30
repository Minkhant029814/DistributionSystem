namespace DistributionSystem.Application.Features.Customers.CreateCustomer;

public sealed record CreateCustomerCommand(
    string CustomerCode,
    string Name,
    string? PhoneNumber,
    string? Address,
    decimal CreditLimit
);