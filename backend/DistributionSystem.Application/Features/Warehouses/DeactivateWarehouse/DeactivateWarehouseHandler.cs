using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Warehouses.DeactivateWarehouse;

public class DeactivateWarehouseHandler
{
    private readonly IWarehouseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateWarehouseHandler(
        IWarehouseRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid warehouse ID.");

        var warehouse = await _repository.GetByIdAsync(
            id, cancellationToken);

        if (warehouse is null)
            throw new NotFoundException("Warehouse not found.");

        warehouse.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}