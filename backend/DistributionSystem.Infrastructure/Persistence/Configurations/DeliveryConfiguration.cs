using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class DeliveryConfiguration
    : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.ToTable("deliveries");

        builder.HasKey(delivery => delivery.Id);

        builder.Property(delivery => delivery.DeliveryAddress)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(delivery => delivery.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(delivery => delivery.Notes)
            .HasMaxLength(500);

        builder.Property(delivery => delivery.CreatedAt)
            .IsRequired();

        builder.HasIndex(delivery => delivery.SalesOrderId)
            .IsUnique();

        builder.HasOne<SalesOrder>()
                .WithOne()
                .HasForeignKey<Delivery>(delivery => delivery.SalesOrderId)
                .OnDelete(DeleteBehavior.Restrict);
    }
}