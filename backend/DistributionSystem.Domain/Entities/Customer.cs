
namespace DistributionSystem.Domain.Entities;

public class Customer
{
    public long Id { get; private set; }

    public string CustomerCode { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? PhoneNumber { get; private set; }

    public string? Address { get; private set; }

    public decimal CreditLimit { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    private Customer() { }

    public Customer(
    string customerCode,
    string name,
    string? phoneNumber,
    string? address,
    decimal creditLimit)
    {
        if (string.IsNullOrWhiteSpace(customerCode))
            throw new ArgumentException("Customer code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.");

        if (creditLimit < 0)
            throw new ArgumentException("Credit limit cannot be negative.");

        CustomerCode = customerCode.Trim();
        Name = name.Trim();
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber)
            ? null
            : phoneNumber.Trim();
        Address = string.IsNullOrWhiteSpace(address)
            ? null
            : address.Trim();
        CreditLimit = creditLimit;
        CreatedAt = DateTime.UtcNow;
    }
    public void UpdateCreditLimit(decimal newLimit)
    {
        if (newLimit < 0)
            throw new ArgumentException("Credit limit cannot be negative.");

        CreditLimit = newLimit;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
    string name,
    string? phoneNumber,
    string? address)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.");

        Name = name.Trim();

        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber)
            ? null
            : phoneNumber.Trim();

        Address = string.IsNullOrWhiteSpace(address)
            ? null
            : address.Trim();

        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
