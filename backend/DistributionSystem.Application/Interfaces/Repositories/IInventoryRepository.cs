using System;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface IInventoryRepository
{

    Task<InventoryBalance?> GetByWarehouseAndProductAsync(long warehouseId, long productId, CancellationToken cancellationToken = default);

    void Add(InventoryBalance balance);
    void AddTransaction(InventoryTransaction transaction);

    Task<List<InventoryTransaction>> GetTransactionsAsync(
    long warehouseId,
    long productId,
    CancellationToken cancellationToken = default);
}
