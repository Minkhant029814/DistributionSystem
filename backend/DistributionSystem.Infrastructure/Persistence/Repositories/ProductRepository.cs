
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly DistributionDbContext _context;

    public ProductRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .FirstOrDefaultAsync(
                product => product.Id == id,
                cancellationToken);
    }

    public async Task<bool> ExistsBySkuAsync(
        string sku,
        CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AnyAsync(
                product => product.SKU == sku,
                cancellationToken);
    }

    public async Task<List<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);
    }

    public void Add(Product product)
    {
        _context.Products.Add(product);
    }

    public async Task<(List<Product> Items, int TotalCount)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    string? search,
    bool? isActive,
    CancellationToken cancellationToken = default)
    {
        var query = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();

            query = query.Where(p =>
                p.Name.Contains(keyword) ||
                p.SKU.Contains(keyword));
        }

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
