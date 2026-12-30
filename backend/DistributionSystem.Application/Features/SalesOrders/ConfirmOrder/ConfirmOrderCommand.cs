namespace DistributionSystem.Application.Features.SalesOrders.ConfirmOrder;

public sealed record ConfirmOrderCommand(
    long OrderId,
    long UserId,
    bool CanOverrideOverdueCredit,
    string? OverrideReason);