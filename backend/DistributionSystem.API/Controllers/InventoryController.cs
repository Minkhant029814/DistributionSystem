using DistributionSystem.API.Contracts.Requests;
using DistributionSystem.API.Contracts.Responses;
using DistributionSystem.Application.Features.Inventory.AdjustStock;
using DistributionSystem.Application.Features.Inventory.GetInventory;
using DistributionSystem.Application.Features.Inventory.GetInventoryTransactions;
using DistributionSystem.Application.Features.Inventory.StockIn;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistributionSystem.API.Controllers;

[Authorize(Roles = "Admin,Manager,Staff")]
[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly StockInHandler _stockInHandler;
    private readonly GetInventoryHandler _getInventoryHandler;

    private readonly AdjustStockHandler _adjustStockHandler;

    private readonly GetInventoryTransactionsHandler _getInventoryTransactionHandler;

    public InventoryController(
        StockInHandler stockInHandler,
        GetInventoryHandler getInventoryHandler,
        AdjustStockHandler adjustStockHandler,
        GetInventoryTransactionsHandler getInventoryTransactionsHandler)
    {
        _stockInHandler = stockInHandler;
        _getInventoryHandler = getInventoryHandler;
        _adjustStockHandler = adjustStockHandler;
        _getInventoryTransactionHandler = getInventoryTransactionsHandler;
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost("stock-in")]
    public async Task<IActionResult> StockIn(
        StockInRequest request,
        CancellationToken cancellationToken)
    {
        var command = new StockInCommand(
            request.WarehouseId,
            request.ProductId,
            request.Quantity,
            request.Notes);

        await _stockInHandler.Handle(command, cancellationToken);

        return Ok(new { message = "Stock added successfully." });
    }

    [HttpGet("{warehouseId:long}/{productId:long}")]
    public async Task<ActionResult<InventoryBalanceResponse>> GetInventory(
        long warehouseId,
        long productId,
        CancellationToken cancellationToken)
    {
        var balance = await _getInventoryHandler.Handle(
            warehouseId,
            productId,
            cancellationToken);

        if (balance is null)
            return NotFound(new { message = "Inventory not found." });

        return Ok(new InventoryBalanceResponse(
            balance.WarehouseId,
            balance.ProductId,
            balance.OnHandQuantity,
            balance.ReservedQuantity,
            balance.AvailableQuantity,
            balance.UpdatedAt));
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost("adjustment")]
    public async Task<IActionResult> AdjustStock(
    AdjustStockRequest request,

    CancellationToken cancellationToken)
    {
        var command = new AdjustStockCommand(
            request.WarehouseId,
            request.ProductId,
            request.Quantity,
            request.Notes);

        await _adjustStockHandler.Handle(command, cancellationToken);

        return Ok(new { message = "Stock adjusted successfully." });
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpGet("{warehouseId:long}/{productId:long}/transactions")]
    public async Task<ActionResult<List<InventoryTransactionResponse>>>
    GetTransactions(
        long warehouseId,
        long productId,
        CancellationToken cancellationToken)
    {
        var transactions = await _getInventoryTransactionHandler.Handle(
            warehouseId,
            productId,
            cancellationToken);

        var response = transactions.Select(x =>
            new InventoryTransactionResponse(
                x.Id,
                x.WarehouseId,
                x.ProductId,
                x.SalesOrderId,
                x.TransactionType,
                x.Quantity,
                x.ReferenceNumber,
                x.Notes,
                x.CreatedAt)).ToList();

        return Ok(response);
    }
}