using DistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributionSystem.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");

        builder.HasKey(role => role.Id);

        builder.Property(role => role.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(role => role.Name)
            .IsUnique();

        builder.Property(role => role.Description)
            .HasMaxLength(200);

        builder.Property(role => role.IsActive)
            .IsRequired();

        builder.Property(role => role.CreatedAt)
            .IsRequired();

        // Initial Roles
        builder.HasData(
            new
            {
                Id = 1L,
                Name = "Admin",
                Description = "System administrator",
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = 2L,
                Name = "Manager",
                Description = "Business operations manager",
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = 3L,
                Name = "Staff",
                Description = "General system staff",
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = 4L,
                Name = "Customer",
                Description = "Customer portal access",
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}