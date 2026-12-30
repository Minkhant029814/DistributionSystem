using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Warehouses.CreateWarehouse;

public class CreateWarehouseHandler
{
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateWarehouseHandler(
        IWarehouseRepository warehouseRepository,
        IUnitOfWork unitOfWork)
    {
        _warehouseRepository = warehouseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<long> Handle(
        CreateWarehouseCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Code))
            throw new ArgumentException("Warehouse code is required.");

        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Warehouse name is required.");

        var exists = await _warehouseRepository.ExistsByCodeAsync(
            command.Code,
            cancellationToken);

        if (exists)
            throw new ConflictException("Warehouse code already exists.");

        var warehouse = new Warehouse(
            command.Code,
            command.Name,
            command.Address);

        _warehouseRepository.Add(warehouse);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return warehouse.Id;
    }
}