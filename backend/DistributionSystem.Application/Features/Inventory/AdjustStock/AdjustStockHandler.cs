using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Application.Features.Inventory.AdjustStock;

public class AdjustStockHandler
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AdjustStockHandler(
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
        AdjustStockCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.WarehouseId <= 0 || command.ProductId <= 0)
            throw new ArgumentException("Invalid warehouse or product ID.");

        if (command.Quantity == 0)
            throw new ArgumentException("Adjustment quantity cannot be zero.");

        if (string.IsNullOrWhiteSpace(command.Notes))
            throw new ArgumentException("Adjustment reason is required.");

        var warehouse = await _warehouseRepository.GetByIdAsync(
            command.WarehouseId, cancellationToken);

        if (warehouse is null || !warehouse.IsActive)
            throw new NotFoundException("Active warehouse not found.");

        var product = await _productRepository.GetByIdAsync(
            command.ProductId, cancellationToken);

        if (product is null || !product.IsActive)
            throw new NotFoundException("Active product not found.");

        var balance = await _inventoryRepository.GetByWarehouseAndProductAsync(
            command.WarehouseId,
            command.ProductId,
            cancellationToken);

        if (balance is null)
            throw new NotFoundException("Inventory balance not found.");

        balance.AdjustStock(command.Quantity);

        var transaction = new InventoryTransaction(
            command.WarehouseId,
            command.ProductId,
            InventoryTransactionType.Adjustment,
            Math.Abs(command.Quantity),
            null,
            null,
            command.Notes);

        _inventoryRepository.AddTransaction(transaction);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}