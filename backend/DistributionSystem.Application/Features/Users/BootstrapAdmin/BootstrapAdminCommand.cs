namespace DistributionSystem.Application.Features.Users.BootstrapAdmin;

public sealed record BootstrapAdminCommand(
    string Username,
    string FullName,
    string? Email,
    string Password);
