
using DistributionSystem.Application.Features.Payments.CreatePayment;
using DistributionSystem.Application.Features.Payments.GetPaymentById;
using DistributionSystem.Application.Features.Payments.GetCustomerPayments;
using Microsoft.AspNetCore.Mvc;
using DistributionSystem.API.Contracts.Requests;
using DistributionSystem.API.Contracts.Responses;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace DistributionSystem.API.Controllers;

[Authorize(Roles = "Admin,Manager,Staff")]
[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly CreatePaymentHandler _createHandler;
    private readonly GetPaymentByIdHandler _getByIdHandler;
    private readonly GetCustomerPaymentsHandler _getCustomerPaymentsHandler;

    public PaymentsController(
        CreatePaymentHandler createHandler,
        GetPaymentByIdHandler getByIdHandler,
        GetCustomerPaymentsHandler getCustomerPaymentsHandler)
    {
        _createHandler = createHandler;
        _getByIdHandler = getByIdHandler;
        _getCustomerPaymentsHandler = getCustomerPaymentsHandler;
    }

    [Authorize(Roles = "Manager,Staff")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePaymentRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!long.TryParse(userIdClaim, out var createdByUserId))
            return Unauthorized();

        var command = new CreatePaymentCommand(
            request.CustomerId,
            request.Amount,
            request.Method,
            request.PaymentDate,
            request.ReferenceNumber,
            request.Allocations.Select(x =>
                new PaymentAllocationCommand(
                    x.SalesOrderId,
                    x.Amount)).ToList(),
            createdByUserId);

        var paymentId = await _createHandler.Handle(
            command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = paymentId },
            new { id = paymentId });
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<PaymentDetailResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var createdByUserId = GetStaffCreatorFilter();
        if (User.IsInRole("Staff") && createdByUserId is null)
            return Unauthorized();

        var payment = await _getByIdHandler.Handle(
            id, cancellationToken, createdByUserId);

        var response = new PaymentDetailResponse(
            payment.Id,
            payment.CustomerId,
            payment.Amount,
            payment.Method,
            payment.Status,
            payment.ReferenceNumber,
            payment.PaymentDate,
            payment.CreatedAt,
            payment.CreatedByUserId,
            payment.Allocations.Select(x =>
                new PaymentAllocationResponse(
                    x.SalesOrderId,
                    x.Amount)).ToList());

        return Ok(response);
    }

    [HttpGet("customer/{customerId:long}")]
    public async Task<ActionResult<List<PaymentResponse>>> GetByCustomer(
        long customerId,
        CancellationToken cancellationToken)
    {
        var createdByUserId = GetStaffCreatorFilter();
        if (User.IsInRole("Staff") && createdByUserId is null)
            return Unauthorized();

        var payments = await _getCustomerPaymentsHandler.Handle(
            customerId, cancellationToken, createdByUserId);

        var response = payments.Select(payment =>
            new PaymentResponse(
                payment.Id,
                payment.CustomerId,
                payment.Amount,
                payment.Method,
                payment.Status,
                payment.ReferenceNumber,
                payment.PaymentDate,
                payment.CreatedAt,
                payment.CreatedByUserId)).ToList();

        return Ok(response);
    }

    private long? GetStaffCreatorFilter()
    {
        if (!User.IsInRole("Staff"))
            return null;

        return long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : null;
    }
}
