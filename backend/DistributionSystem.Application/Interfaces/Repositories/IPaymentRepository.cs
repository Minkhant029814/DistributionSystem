using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default,
        long? createdByUserId = null);

    Task<List<Payment>> GetByCustomerIdAsync(
        long customerId,
        CancellationToken cancellationToken = default,
        long? createdByUserId = null);

    void Add(Payment payment);
}