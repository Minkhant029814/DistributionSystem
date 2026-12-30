
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.UnitTests;

public class ProductTests
{
    [Fact]
    public void CreateProduct_WithValidData_ShouldSucceed()
    {
        var product = new Product(
            "SKU001",
            "Rice",
            "Premium quality rice",
            25000m,
            "Bag",
            5m);

        Assert.Equal("SKU001", product.SKU);
        Assert.Equal("Rice", product.Name);
        Assert.Equal("Premium quality rice", product.Description);
        Assert.Equal(25000m, product.DefaultPrice);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void CreateProduct_WithNegativePrice_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            new Product(
                "SKU001",
                "Rice",
                null,
                -100m,
                "Bag",
                5m));
    }

    [Fact]
    public void UpdatePrice_WithNegativeValue_ShouldThrow()
    {
        var product = new Product(
            "SKU001",
            "Rice",
            null,
            25000m,
            "Bag",
            5m);

        Assert.Throws<ArgumentException>(() =>
            product.UpdatePrice(-100m));
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveFalse()
    {
        var product = new Product(
            "SKU001",
            "Rice",
            null,
            25000m,
            "Bag",
            5m);

        product.Deactivate();

        Assert.False(product.IsActive);
    }

    [Fact]
    public void CreateProduct_WithNullDescription_ShouldSucceed()
    {
        var product = new Product(
            "SKU001",
            "Rice",
            null,
            25000m,
            "Bag",
            5m);

        Assert.Null(product.Description);
    }
}
