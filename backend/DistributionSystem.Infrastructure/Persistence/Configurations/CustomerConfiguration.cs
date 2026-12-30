using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");

        builder.HasKey(customer => customer.Id);

        builder.Property(customer => customer.CustomerCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(customer => customer.CustomerCode)
            .IsUnique();

        builder.Property(customer => customer.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(customer => customer.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(customer => customer.Address)
            .HasMaxLength(500);

        builder.Property(customer => customer.CreditLimit)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(customer => customer.IsActive)
            .IsRequired();
    }
}