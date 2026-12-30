
using System.ComponentModel.DataAnnotations;
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.API.Contracts.Requests;

public class CreatePaymentRequest
{
    [Range(1, long.MaxValue)]
    public long CustomerId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999")]
    public decimal Amount { get; set; }

    public PaymentMethod Method { get; set; }

    public DateTime PaymentDate { get; set; }

    [MaxLength(100)]
    public string? ReferenceNumber { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreatePaymentAllocationRequest> Allocations { get; set; } = [];
}

public class CreatePaymentAllocationRequest
{
    [Range(1, long.MaxValue)]
    public long SalesOrderId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999")]
    public decimal Amount { get; set; }
}
