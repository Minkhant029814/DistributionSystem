using DistributionSystem.API.Contracts.Requests;
using DistributionSystem.API.Contracts.Responses;
using DistributionSystem.Application.Features.Warehouses.CreateWarehouse;
using DistributionSystem.Application.Features.Warehouses.DeactivateWarehouse;
using DistributionSystem.Application.Features.Warehouses.GetWarehouseById;
using DistributionSystem.Application.Features.Warehouses.GetWarehouses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistributionSystem.API.Controllers;

[Authorize(Roles = "Admin,Manager,Staff")]
[ApiController]
[Route("api/[controller]")]
public class WarehousesController : ControllerBase
{
    private readonly CreateWarehouseHandler _createHandler;
    private readonly GetWarehouseByIdHandler _getByIdHandler;
    private readonly GetWarehousesHandler _getWarehouseshandler;
    private readonly DeactivateWarehouseHandler _deactivateWarehouseHandler;

    public WarehousesController(
        CreateWarehouseHandler createHandler,
        GetWarehouseByIdHandler getByIdHandler,
        GetWarehousesHandler getWarehousesHandler,
        DeactivateWarehouseHandler deactivateWarehouseHandler)
    {
        _createHandler = createHandler;
        _getByIdHandler = getByIdHandler;
        _getWarehouseshandler = getWarehousesHandler;
        _deactivateWarehouseHandler = deactivateWarehouseHandler;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateWarehouseCommand(
            request.Code,
            request.Name,
            request.Address);

        var id = await _createHandler.Handle(
            command,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new { id });
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<WarehouseResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var warehouse = await _getByIdHandler.Handle(
            id,
            cancellationToken);

        return Ok(new WarehouseResponse(
            warehouse.Id,
            warehouse.Code,
            warehouse.Name,
            warehouse.Address,
            warehouse.IsActive,
            warehouse.CreatedAt));
    }

    [HttpGet]
    public async Task<ActionResult<List<WarehouseResponse>>> GetAll(
    CancellationToken cancellationToken)
    {
        var warehouses = await _getWarehouseshandler.Handle(cancellationToken);

        var response = warehouses.Select(x => new WarehouseResponse(
            x.Id,
            x.Code,
            x.Name,
            x.Address,
            x.IsActive,
            x.CreatedAt)).ToList();

        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Deactivate(
    long id,
    [FromServices] DeactivateWarehouseHandler handler,
    CancellationToken cancellationToken)
    {
        await handler.Handle(id, cancellationToken);
        return NoContent();
    }
}