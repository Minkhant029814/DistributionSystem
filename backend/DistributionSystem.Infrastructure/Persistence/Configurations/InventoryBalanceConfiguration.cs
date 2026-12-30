using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class InventoryBalanceConfiguration
    : IEntityTypeConfiguration<InventoryBalance>
{
    public void Configure(EntityTypeBuilder<InventoryBalance> builder)
    {
        builder.ToTable("inventory_balances");

        builder.HasKey(inventory => inventory.Id);

        builder.HasIndex(inventory => new
        {
            inventory.WarehouseId,
            inventory.ProductId
        })
        .IsUnique();

        builder.Property(inventory => inventory.OnHandQuantity)
            .HasPrecision(18, 3)
            .IsRequired();

        builder.Property(inventory => inventory.ReservedQuantity)
            .HasPrecision(18, 3)
            .IsRequired();

        builder.Ignore(inventory => inventory.AvailableQuantity);

        builder.HasOne<Warehouse>()
                .WithMany()
                .HasForeignKey(inventory => inventory.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(inventory => inventory.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}