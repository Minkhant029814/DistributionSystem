using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface IWarehouseRepository
{
    Task<Warehouse?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(
        string code,
        CancellationToken cancellationToken = default);

    Task<List<Warehouse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    void Add(Warehouse warehouse);
}