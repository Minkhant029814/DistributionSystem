using System.ComponentModel.DataAnnotations;
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.API.Contracts.Requests;

public class CreateOrderRequest
{
    [Range(1, long.MaxValue)]
    public long CustomerId { get; set; }

    [Range(1, long.MaxValue)]
    public long WarehouseId { get; set; }

    public DateTime? DueDate { get; set; }

    [EnumDataType(typeof(OrderPaymentType))]
    public OrderPaymentType PaymentType { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}

public class CreateOrderItemRequest
{
    [Range(1, long.MaxValue)]
    public long ProductId { get; set; }

    [Range(typeof(decimal), "0.001", "999999999")]
    public decimal Quantity { get; set; }
}