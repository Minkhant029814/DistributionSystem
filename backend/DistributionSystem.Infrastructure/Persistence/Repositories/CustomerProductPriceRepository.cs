using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class CustomerProductPriceRepository
    : ICustomerProductPriceRepository
{
    private readonly DistributionDbContext _context;

    public CustomerProductPriceRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerProductPrice?> GetEffectivePriceAsync(
        long customerId,
        long productId,
        DateTime date,
        CancellationToken cancellationToken = default)
    {
        return await _context.CustomerProductPrices
            .AsNoTracking()
            .Where(x =>
                x.CustomerId == customerId &&
                x.ProductId == productId &&
                x.EffectiveFrom <= date &&
                (x.EffectiveTo == null || x.EffectiveTo > date))
            .OrderByDescending(x => x.EffectiveFrom)
            .FirstOrDefaultAsync(cancellationToken);
    }
}