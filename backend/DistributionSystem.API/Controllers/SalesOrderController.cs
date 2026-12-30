using DistributionSystem.API.Contracts.Requests;
using DistributionSystem.API.Contracts.Responses;
using DistributionSystem.Application.Features.SalesOrders.ConfirmOrder;
using DistributionSystem.Application.Features.SalesOrders.CreateOrder;
using DistributionSystem.Application.Features.SalesOrders.GetOrderById;
using DistributionSystem.Application.Features.SalesOrders.GetOrders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DistributionSystem.API.Controllers;

[Authorize(Roles = "Admin,Manager,Staff")]
[ApiController]
[Route("api/[controller]")]
public class SalesOrdersController : ControllerBase
{
    private readonly CreateOrderHandler _createOrderHandler;
    private readonly GetOrdersHandler _getOrdersHandler;
    private readonly GetOrderByIdHandler _getOrderByIdHandler;
    private readonly ConfirmOrderHandler _confirmOrderHandler;

    public SalesOrdersController(CreateOrderHandler createOrderHandler,
     GetOrdersHandler getOrdersHandler,
     GetOrderByIdHandler getOrderByIdHandler,
     ConfirmOrderHandler confirmOrderHandler)
    {
        _createOrderHandler = createOrderHandler;
        _getOrdersHandler = getOrdersHandler;
        _getOrderByIdHandler = getOrderByIdHandler;
        _confirmOrderHandler = confirmOrderHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(
            request.CustomerId,
            request.WarehouseId,
            request.DueDate,
            request.PaymentType,
            request.Items.Select(x =>
                new CreateOrderItemCommand(
                    x.ProductId,
                    x.Quantity)).ToList());

        var id = await _createOrderHandler.Handle(
            command,
            cancellationToken);

        return StatusCode(201, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken cancellationToken = default)
    {
        var result = await _getOrdersHandler.Handle(
            pageNumber,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<SalesOrderDetailResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var order = await _getOrderByIdHandler.Handle(
            id,
            cancellationToken);

        var response = new SalesOrderDetailResponse(
            order.Id,
            order.OrderNumber,
            order.CustomerId,
            order.WarehouseId,
            order.OrderDate,
            order.DueDate,
            order.Status.ToString(),
            order.TotalAmount,
            order.Items.Select(x => new SalesOrderItemResponse(
                x.ProductId,
                x.Quantity,
                x.UnitPrice,
                x.LineTotal)).ToList());

        return Ok(response);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost("{id:long}/confirm")]
    public async Task<IActionResult> Confirm(
    long id,
    [FromBody] ConfirmOrderRequest request,
    CancellationToken cancellationToken)
    {
        if (!long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        await _confirmOrderHandler.Handle(
            new ConfirmOrderCommand(
                id,
                userId,
                User.IsInRole("Manager"),
                request.OverrideReason),
            cancellationToken);

        return NoContent();
    }
}