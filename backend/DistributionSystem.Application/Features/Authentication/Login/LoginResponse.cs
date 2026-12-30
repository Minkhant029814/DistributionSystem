using System;

namespace DistributionSystem.API.Contracts.Responses;

public record LoginResponse(
    string AccessToken,
    DateTime ExpiresAt,
    long UserId,
    string Username,
    string FullName,
    string Role);
