using System.ComponentModel.DataAnnotations;

namespace DistributionSystem.API.Contracts.Requests;

public class CreateWarehouseRequest
{
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Address { get; set; }
}