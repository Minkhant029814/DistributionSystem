using System.ComponentModel.DataAnnotations;

namespace DistributionSystem.API.Contracts.Requests;

public sealed record CreateCustomerRequest(
    [Required]
    [StringLength(30, MinimumLength = 2)]
    string CustomerCode,

    [Required]
    [StringLength(150, MinimumLength = 2)]
    string Name,

    [StringLength(30)]
    string? PhoneNumber,

    [StringLength(500)]
    string? Address,

    [Range(typeof(decimal), "0", "9999999999999999")]
    decimal CreditLimit
);