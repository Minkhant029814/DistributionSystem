
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly DistributionDbContext _context;

    public RoleRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public async Task<Role?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public Task<Role?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                role => role.Name == name,
                cancellationToken);
    }

    public Task<List<Role>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.Roles
            .AsNoTracking()
            .OrderBy(role => role.Name)
            .ToListAsync(cancellationToken);
    }
}
