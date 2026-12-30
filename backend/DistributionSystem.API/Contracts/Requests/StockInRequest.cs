using System.ComponentModel.DataAnnotations;

namespace DistributionSystem.API.Contracts.Requests;

public class StockInRequest
{
    [Range(1, long.MaxValue)]
    public long WarehouseId { get; set; }

    [Range(1, long.MaxValue)]
    public long ProductId { get; set; }

    [Range(typeof(decimal), "0.001", "999999999")]
    public decimal Quantity { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}