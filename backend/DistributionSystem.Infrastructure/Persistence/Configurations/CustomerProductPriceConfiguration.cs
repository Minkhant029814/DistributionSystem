using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class CustomerProductPriceConfiguration
    : IEntityTypeConfiguration<CustomerProductPrice>
{
    public void Configure(EntityTypeBuilder<CustomerProductPrice> builder)
    {
        builder.ToTable("customer_product_prices");

        builder.HasKey(price => price.Id);

        builder.Property(price => price.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(price => price.EffectiveFrom)
            .IsRequired();

        builder.Property(price => price.EffectiveTo);

        builder.Property(price => price.CreatedAt)
            .IsRequired();

        builder.HasIndex(price => new
        {
            price.CustomerId,
            price.ProductId,
            price.EffectiveFrom
        });
        // Customer Relationship
        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(price => price.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Product Relationship
        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(price => price.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}