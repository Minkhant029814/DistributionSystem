using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class OrderStatusHistoryConfiguration
    : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("order_status_histories");

        builder.HasKey(history => history.Id);

        builder.Property(history => history.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(history => history.Notes)
            .HasMaxLength(500);

        builder.Property(history => history.CreatedAt)
            .IsRequired();

        builder.HasIndex(history => new
        {
            history.SalesOrderId,
            history.CreatedAt
        });

        builder.HasOne<SalesOrder>()
                .WithMany()
                .HasForeignKey(history => history.SalesOrderId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(history => history.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
    }
}