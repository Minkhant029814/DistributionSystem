
namespace DistributionSystem.API.Contracts.Responses;

public sealed record ApiErrorResponse(
    int StatusCode,
    string Message,
    string? TraceId,
    DateTime Timestamp
);
