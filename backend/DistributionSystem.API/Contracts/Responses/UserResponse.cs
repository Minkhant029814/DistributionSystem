namespace DistributionSystem.API.Contracts.Responses;

public sealed record UserResponse(
    long Id,
    string Username,
    string FullName,
    string? Email,
    long RoleId,
    long? CustomerId,
    string Role,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
