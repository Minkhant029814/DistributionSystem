
using System.ComponentModel.DataAnnotations;

namespace DistributionSystem.API.Contracts.Requests;

public sealed record CreateProductRequest(
    [Required]
    [StringLength(50, MinimumLength = 2)]
    string SKU,

    [Required]
    [StringLength(150, MinimumLength = 2)]
    string Name,

    [StringLength(500)]
    string? Description,

    [Range(typeof(decimal), "0", "9999999999999999")]
    decimal DefaultPrice,

    [Required]
    [StringLength(30)]
    string Unit,

    [Range(typeof(decimal), "0", "9999999999999999")]
    decimal MinimumStockLevel
);
