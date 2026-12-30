using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Application.Features.Inventory.StockIn;

public class StockInHandler
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StockInHandler(
        IInventoryRepository inventoryRepository,
        IWarehouseRepository warehouseRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _inventoryRepository = inventoryRepository;
        _warehouseRepository = warehouseRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        StockInCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.WarehouseId <= 0 || command.ProductId <= 0)
            throw new ArgumentException("Invalid warehouse or product ID.");

        if (command.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var warehouse = await _warehouseRepository.GetByIdAsync(
            command.WarehouseId, cancellationToken);

        if (warehouse is null || !warehouse.IsActive)
            throw new NotFoundException("Active warehouse not found.");

        var product = await _productRepository.GetByIdAsync(
            command.ProductId, cancellationToken);

        if (product is null || !product.IsActive)
            throw new NotFoundException("Active product not found.");

        var balance = await _inventoryRepository
            .GetByWarehouseAndProductAsync(
                command.WarehouseId,
                command.ProductId,
                cancellationToken);

        if (balance is null)
        {
            balance = new InventoryBalance(
                command.WarehouseId,
                command.ProductId);

            _inventoryRepository.Add(balance);
        }

        balance.AddStock(command.Quantity);

        var transaction = new InventoryTransaction(
            command.WarehouseId,
            command.ProductId,
            InventoryTransactionType.StockIn,
            command.Quantity,
            null,
            null,
            command.Notes);

        _inventoryRepository.AddTransaction(transaction);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}