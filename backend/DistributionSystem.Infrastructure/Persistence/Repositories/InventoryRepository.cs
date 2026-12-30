
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly DistributionDbContext _context;

    public InventoryRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public void Add(InventoryBalance balance)
    {
        _context.InventoryBalances.Add(balance);
    }

    public void AddTransaction(InventoryTransaction transaction)
    {
        _context.InventoryTransactions.Add(transaction);
    }

    public Task<InventoryBalance?> GetByWarehouseAndProductAsync(
        long warehouseId,
        long productId,
        CancellationToken cancellationToken = default)
    {
        return _context.InventoryBalances
            .FirstOrDefaultAsync(
                inventory =>
                    inventory.WarehouseId == warehouseId &&
                    inventory.ProductId == productId,
                cancellationToken);
    }

    public async Task<List<InventoryTransaction>> GetTransactionsAsync(
    long warehouseId,
    long productId,
    CancellationToken cancellationToken = default)
    {
        return await _context.InventoryTransactions
            .AsNoTracking()
            .Where(x =>
                x.WarehouseId == warehouseId &&
                x.ProductId == productId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
