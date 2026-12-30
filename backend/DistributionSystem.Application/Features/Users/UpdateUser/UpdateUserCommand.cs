namespace DistributionSystem.Application.Features.Users.UpdateUser;

public sealed record UpdateUserCommand(
    long Id,
    string Username,
    string FullName,
    string? Email,
    string Role,
    string? Password,
    long? CustomerId);
