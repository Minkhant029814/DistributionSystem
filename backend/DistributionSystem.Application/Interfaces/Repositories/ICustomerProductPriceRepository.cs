using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface ICustomerProductPriceRepository
{
    Task<CustomerProductPrice?> GetEffectivePriceAsync(
        long customerId,
        long productId,
        DateTime date,
        CancellationToken cancellationToken = default);
}