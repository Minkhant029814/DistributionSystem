namespace DistributionSystem.Application.Features.Users.CreateUser;

public sealed record CreateUserCommand(
    string Username,
    string FullName,
    string? Email,
    string Password,
    string Role,
    long? CustomerId);
