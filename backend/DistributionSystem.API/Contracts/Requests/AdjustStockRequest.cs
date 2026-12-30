using System.ComponentModel.DataAnnotations;

namespace DistributionSystem.API.Contracts.Requests;

public class AdjustStockRequest
{
    [Range(1, long.MaxValue)]
    public long WarehouseId { get; set; }

    [Range(1, long.MaxValue)]
    public long ProductId { get; set; }

    public decimal Quantity { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Notes { get; set; } = string.Empty;
}