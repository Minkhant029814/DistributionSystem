using System.ComponentModel.DataAnnotations;

namespace DistributionSystem.API.Contracts.Requests;

public sealed class CreateUserRequest
{
    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    [Required, MinLength(12), MaxLength(200)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Role { get; set; } = string.Empty;

    public long? CustomerId { get; set; }
}
