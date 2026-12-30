namespace DistributionSystem.Application.Interfaces.Services;

public sealed record GeneratedJwtToken(
    string AccessToken,
    DateTime ExpiresAt);
