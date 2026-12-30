using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Warehouses.GetWarehouses;

public class GetWarehousesHandler
{
    private readonly IWarehouseRepository _repository;

    public GetWarehousesHandler(IWarehouseRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Warehouse>> Handle(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}