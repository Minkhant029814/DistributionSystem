using DistributionSystem.API.Contracts.Requests;
using DistributionSystem.API.Contracts.Responses;
using DistributionSystem.Application.Features.Customers.CreateCustomer;
using DistributionSystem.Application.Features.Customers.DeactivateCustomer;
using DistributionSystem.Application.Features.Customers.GetCustomerById;
using DistributionSystem.Application.Features.Customers.GetCustomers;
using DistributionSystem.Application.Features.Customers.UpdateCustomer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistributionSystem.API.Controllers;

[Authorize(Roles = "Admin,Manager,Staff")]
[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly CreateCustomerHandler _handler;
    private readonly GetCustomerByIdHandler _getByIdHandler;
    private readonly GetCustomersHandler _getCustomersHandler;

    private readonly UpdateCustomerHandler _updateHandler;
    private readonly DeactivateCustomerHandler _deactivateHandler;

    public CustomersController(
     CreateCustomerHandler handler,
     GetCustomerByIdHandler getByIdHandler,
     GetCustomersHandler getCustomersHandler,
     UpdateCustomerHandler updateCustomerHandler,
     DeactivateCustomerHandler deactivateCustomerHandler)
    {
        _handler = handler;
        _getByIdHandler = getByIdHandler;
        _getCustomersHandler = getCustomersHandler;
        _updateHandler = updateCustomerHandler;
        _deactivateHandler = deactivateCustomerHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var creditLimit = User.IsInRole("Staff") ? 0 : request.CreditLimit;
        var command = new CreateCustomerCommand(
            request.CustomerCode,
            request.Name,
            request.PhoneNumber,
            request.Address,
            creditLimit);

        var customerId = await _handler.HandleAsync(
            command,
            cancellationToken);

        var response = new CustomerResponse(
            customerId,
            request.CustomerCode,
            request.Name,
            request.PhoneNumber,
            request.Address,
            creditLimit,
            true,
            DateTime.UtcNow);

        return CreatedAtAction(
            nameof(GetById),
            new { id = customerId },
            response);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
    long id,
    CancellationToken cancellationToken)
    {
        var customer = await _getByIdHandler.HandleAsync(
            id,
            cancellationToken);

        var response = new CustomerResponse(
            customer.Id,
            customer.CustomerCode,
            customer.Name,
            customer.PhoneNumber,
            customer.Address,
            customer.CreditLimit,
            customer.IsActive,
            customer.CreatedAt);

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search = null,
    [FromQuery] bool? isActive = true,
    CancellationToken cancellationToken = default)
    {
        var query = new CustomerQuery(
            pageNumber,
            pageSize,
            search,
            isActive);

        var result = await _getCustomersHandler.HandleAsync(
            query,
            cancellationToken);

        var response = new
        {
            result.PageNumber,
            result.PageSize,
            result.TotalCount,
            result.TotalPages,
            Items = result.Items.Select(c => new CustomerResponse(
                c.Id,
                c.CustomerCode,
                c.Name,
                c.PhoneNumber,
                c.Address,
                c.CreditLimit,
                c.IsActive,
                c.CreatedAt))
        };

        return Ok(response);
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
    long id,
    UpdateCustomerRequest request,
    CancellationToken cancellationToken)
    {
        var creditLimit = request.CreditLimit;
        if (User.IsInRole("Staff"))
        {
            var existingCustomer = await _getByIdHandler.HandleAsync(id, cancellationToken);
            creditLimit = existingCustomer.CreditLimit;
        }

        var command = new UpdateCustomerCommand(
            id,
            request.Name,
            request.PhoneNumber,
            request.Address,
            creditLimit);

        await _updateHandler.HandleAsync(
            command,
            cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
    long id,
    CancellationToken cancellationToken)
    {
        await _deactivateHandler.HandleAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}