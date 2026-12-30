
namespace DistributionSystem.Application.Features.Authentication.Login;

public record LoginCommand(
    string Username,
    string Password);
