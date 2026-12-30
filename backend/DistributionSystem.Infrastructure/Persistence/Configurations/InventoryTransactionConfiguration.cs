using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class InventoryTransactionConfiguration
    : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
    {
        builder.ToTable("inventory_transactions");

        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.TransactionType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(transaction => transaction.Quantity)
            .HasPrecision(18, 3)
            .IsRequired();

        builder.Property(transaction => transaction.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(transaction => transaction.Notes)
            .HasMaxLength(500);

        builder.Property(transaction => transaction.CreatedAt)
            .IsRequired();

        builder.HasIndex(transaction => new
        {
            transaction.WarehouseId,
            transaction.ProductId,
            transaction.CreatedAt
        });

        builder.HasOne<Warehouse>()
                .WithMany()
                .HasForeignKey(transaction => transaction.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Product>()
                .WithMany()
                .HasForeignKey(transaction => transaction.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SalesOrder>()
    .WithMany()
    .HasForeignKey(transaction => transaction.SalesOrderId)
    .OnDelete(DeleteBehavior.Restrict);
    }
}