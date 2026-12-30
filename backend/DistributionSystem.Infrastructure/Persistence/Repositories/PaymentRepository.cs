using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly DistributionDbContext _context;

    public PaymentRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default,
        long? createdByUserId = null)
    {
        var query = _context.Payments
            .Include(x => x.Allocations)
            .Where(x => x.Id == id);

        if (createdByUserId.HasValue)
            query = query.Where(x => x.CreatedByUserId == createdByUserId.Value);

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<Payment>> GetByCustomerIdAsync(
        long customerId,
        CancellationToken cancellationToken = default,
        long? createdByUserId = null)
    {
        var query = _context.Payments
            .AsNoTracking()
            .Where(x => x.CustomerId == customerId);

        if (createdByUserId.HasValue)
            query = query.Where(x => x.CreatedByUserId == createdByUserId.Value);

        return await query
            .OrderByDescending(x => x.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    public void Add(Payment payment)
    {
        _context.Payments.Add(payment);
    }
}