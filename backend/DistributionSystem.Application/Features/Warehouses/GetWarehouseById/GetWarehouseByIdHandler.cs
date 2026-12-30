using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Warehouses.GetWarehouseById;

public class GetWarehouseByIdHandler
{
    private readonly IWarehouseRepository _repository;

    public GetWarehouseByIdHandler(IWarehouseRepository repository)
    {
        _repository = repository;
    }

    public async Task<Warehouse> Handle(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid warehouse ID.");

        var warehouse = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (warehouse is null)
            throw new NotFoundException("Warehouse not found.");

        return warehouse;
    }
}