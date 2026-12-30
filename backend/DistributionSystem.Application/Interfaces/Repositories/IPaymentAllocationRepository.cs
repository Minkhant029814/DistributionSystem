using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface IPaymentAllocationRepository
{
    Task<decimal> GetTotalAllocatedAsync(
        long orderId,
        CancellationToken cancellationToken = default);

    void Add(PaymentAllocation allocation);
}