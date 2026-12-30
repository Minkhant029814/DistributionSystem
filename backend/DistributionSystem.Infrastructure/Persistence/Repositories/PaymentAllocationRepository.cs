using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class PaymentAllocationRepository
    : IPaymentAllocationRepository
{
    private readonly DistributionDbContext _context;

    public PaymentAllocationRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> GetTotalAllocatedAsync(
        long orderId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PaymentAllocations
            .Where(x => x.SalesOrderId == orderId)
            .SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m;
    }

    public void Add(PaymentAllocation allocation)
    {
        _context.PaymentAllocations.Add(allocation);
    }
}