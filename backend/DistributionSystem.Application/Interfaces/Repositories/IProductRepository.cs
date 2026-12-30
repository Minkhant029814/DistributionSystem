
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySkuAsync(
        string sku,
        CancellationToken cancellationToken = default);

    Task<(List<Product> Items, int TotalCount)> GetPagedAsync(
     int pageNumber,
     int pageSize,
     string? search,
     bool? isActive,
     CancellationToken cancellationToken = default);
    void Add(Product product);
}
