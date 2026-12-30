
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.API.Contracts.Responses;

public record PaymentAllocationResponse(
    long SalesOrderId,
    decimal Amount);

public record PaymentDetailResponse(
    long Id,
    long CustomerId,
    decimal Amount,
    PaymentMethod Method,
    PaymentStatus Status,
    string? ReferenceNumber,
    DateTime PaymentDate,
    DateTime CreatedAt,
    long? CreatedByUserId,
    List<PaymentAllocationResponse> Allocations);
