
using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class PaymentAllocationConfiguration
    : IEntityTypeConfiguration<PaymentAllocation>
{
    public void Configure(EntityTypeBuilder<PaymentAllocation> builder)
    {
        builder.ToTable("payment_allocations");

        builder.HasKey(allocation => allocation.Id);

        builder.Property(allocation => allocation.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne<SalesOrder>()
            .WithMany()
            .HasForeignKey(allocation => allocation.SalesOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
