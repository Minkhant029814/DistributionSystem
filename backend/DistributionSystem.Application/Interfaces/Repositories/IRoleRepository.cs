
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<Role?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default);

    Task<List<Role>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
