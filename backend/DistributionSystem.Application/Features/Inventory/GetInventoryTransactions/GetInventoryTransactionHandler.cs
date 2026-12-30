using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Inventory.GetInventoryTransactions;

public class GetInventoryTransactionsHandler
{
    private readonly IInventoryRepository _repository;

    public GetInventoryTransactionsHandler(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<InventoryTransaction>> Handle(
        long warehouseId,
        long productId,
        CancellationToken cancellationToken = default)
    {
        if (warehouseId <= 0 || productId <= 0)
            throw new ArgumentException("Invalid warehouse or product ID.");

        return await _repository.GetTransactionsAsync(
            warehouseId,
            productId,
            cancellationToken);
    }
}