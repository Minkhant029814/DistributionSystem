namespace DistributionSystem.Application.Common.Models;

public sealed record PagedResult<T>(
    List<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages
);