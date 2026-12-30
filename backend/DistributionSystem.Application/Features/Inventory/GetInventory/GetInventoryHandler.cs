using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Inventory.GetInventory;

public class GetInventoryHandler
{
    private readonly IInventoryRepository _repository;

    public GetInventoryHandler(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<InventoryBalance?> Handle(
        long warehouseId,
        long productId,
        CancellationToken cancellationToken = default)
    {
        if (warehouseId <= 0 || productId <= 0)
            throw new ArgumentException("Invalid warehouse or product ID.");

        return await _repository.GetByWarehouseAndProductAsync(
            warehouseId,
            productId,
            cancellationToken);
    }
}