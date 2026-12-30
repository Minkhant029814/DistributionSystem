using System.ComponentModel.DataAnnotations;

namespace DistributionSystem.API.Contracts.Requests;

public sealed record UpdateCustomerRequest(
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