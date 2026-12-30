using DistributionSystem.Domain.Entities;

namespace DistributionSystem.UnitTests.Domain.Entities;

public class CustomerTests
{
    [Fact]
    public void CreateCustomer_WithValidData_ShouldCreateCustomer()
    {
        // Arrange
        var customerCode = "CUS001";
        var name = "Mg Mg";
        var phoneNumber = "09123456789";
        var address = "Yangon";
        var creditLimit = 500000m;

        // Act
        var customer = new Customer(
            customerCode,
            name,
            phoneNumber,
            address,
            creditLimit);

        // Assert
        Assert.Equal(customerCode, customer.CustomerCode);
        Assert.Equal(name, customer.Name);
        Assert.Equal(phoneNumber, customer.PhoneNumber);
        Assert.Equal(address, customer.Address);
        Assert.Equal(creditLimit, customer.CreditLimit);
        Assert.True(customer.IsActive);
        Assert.True(customer.CreatedAt <= DateTime.UtcNow);
        Assert.Null(customer.UpdatedAt);
    }

    [Fact]
    public void CreateCustomer_WithEmptyCode_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer(
                "",
                "Mg Mg",
                null,
                null,
                500000m));
    }

    [Fact]
    public void CreateCustomer_WithEmptyName_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer(
                "CUS001",
                "",
                null,
                null,
                500000m));
    }

    [Fact]
    public void CreateCustomer_WithNegativeCreditLimit_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer(
                "CUS001",
                "Mg Mg",
                null,
                null,
                -100m));
    }

    [Fact]
    public void CreateCustomer_WithOptionalFieldsNull_ShouldCreateCustomer()
    {
        var customer = new Customer(
            "CUS001",
            "Mg Mg",
            null,
            null,
            0m);

        Assert.Null(customer.PhoneNumber);
        Assert.Null(customer.Address);
        Assert.Equal(0m, customer.CreditLimit);
    }

    [Fact]
    public void UpdateCreditLimit_WithValidValue_ShouldUpdateCreditLimit()
    {
        // Arrange
        var customer = new Customer(
            "CUS001",
            "Mg Mg",
            null,
            null,
            500000m);

        // Act
        customer.UpdateCreditLimit(1000000m);

        // Assert
        Assert.Equal(1000000m, customer.CreditLimit);
        Assert.NotNull(customer.UpdatedAt);
    }

    [Fact]
    public void UpdateCreditLimit_WithNegativeValue_ShouldThrowException()
    {
        var customer = new Customer(
            "CUS001",
            "Mg Mg",
            null,
            null,
            500000m);

        Assert.Throws<ArgumentException>(() =>
            customer.UpdateCreditLimit(-100m));
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveFalse()
    {
        var customer = new Customer(
            "CUS001",
            "Mg Mg",
            null,
            null,
            500000m);

        customer.Deactivate();

        Assert.False(customer.IsActive);
        Assert.NotNull(customer.UpdatedAt);
    }
}