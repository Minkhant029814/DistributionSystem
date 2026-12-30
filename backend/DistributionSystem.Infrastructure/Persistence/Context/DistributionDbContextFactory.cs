using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DistributionSystem.Infrastructure.Persistence.Context;

public class DistributionDbContextFactory
    : IDesignTimeDbContextFactory<DistributionDbContext>
{
    public DistributionDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection string is missing.");
        }

        var options =
            new DbContextOptionsBuilder<DistributionDbContext>();

        options.UseMySql(
            connectionString,
            ServerVersion.AutoDetect(connectionString));

        return new DistributionDbContext(options.Options);
    }
}