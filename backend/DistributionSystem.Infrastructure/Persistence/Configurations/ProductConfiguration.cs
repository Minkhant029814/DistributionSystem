using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(product => product.Id);

        builder.Property(product => product.SKU)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(product => product.SKU)
            .IsUnique();

        builder.Property(product => product.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(product => product.Description)
            .HasMaxLength(500);

        builder.Property(product => product.DefaultPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(product => product.Unit)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(product => product.MinimumStockLevel)
            .HasPrecision(18, 3)
            .IsRequired();

        builder.Property(product => product.IsActive)
            .IsRequired();

        builder.Property(product => product.CreatedAt)
            .IsRequired();

        builder.Property(product => product.UpdatedAt);
    }
}