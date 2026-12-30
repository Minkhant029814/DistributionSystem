
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Application.Features.Payments.CreatePayment;

public record PaymentAllocationCommand(
    long SalesOrderId,
    decimal Amount);

public record CreatePaymentCommand(
    long CustomerId,
    decimal Amount,
    PaymentMethod Method,
    DateTime PaymentDate,
    string? ReferenceNumber,
    List<PaymentAllocationCommand> Allocations,
    long CreatedByUserId);
