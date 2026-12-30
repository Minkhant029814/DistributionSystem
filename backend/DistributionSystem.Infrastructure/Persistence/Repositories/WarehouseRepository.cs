using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class WarehouseRepository : IWarehouseRepository
{
    private readonly DistributionDbContext _context;

    public WarehouseRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public async Task<Warehouse?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Warehouses
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        return await _context.Warehouses
            .AnyAsync(
                x => x.Code == code,
                cancellationToken);
    }

    public async Task<List<Warehouse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Warehouses
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public void Add(Warehouse warehouse)
    {
        _context.Warehouses.Add(warehouse);
    }
}