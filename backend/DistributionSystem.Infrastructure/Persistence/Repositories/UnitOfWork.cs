
using System.Data;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly DistributionDbContext _context;

    public UnitOfWork(DistributionDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecuteInTransactionAsync(
        Func<Task> action,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        await action();
        await transaction.CommitAsync(cancellationToken);
    }
}
