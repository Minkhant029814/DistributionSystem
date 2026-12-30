using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(
        string customerCode,
        CancellationToken cancellationToken = default);

    Task<(List<Customer> Items, int TotalCount)> GetPagedAsync(
int pageNumber,
int pageSize,
string? search,
bool? isActive,
CancellationToken cancellationToken = default);

    void Add(Customer customer);
}