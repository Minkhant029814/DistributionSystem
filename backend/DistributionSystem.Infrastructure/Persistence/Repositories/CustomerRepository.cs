using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly DistributionDbContext _context;

    public CustomerRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public Task<Customer?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return _context.Customers.FirstOrDefaultAsync(
            c => c.Id == id,
            cancellationToken);
    }

    public Task<bool> ExistsByCodeAsync(
        string customerCode,
        CancellationToken cancellationToken = default)
    {
        return _context.Customers.AnyAsync(
            c => c.CustomerCode == customerCode,
            cancellationToken);
    }
    public async Task<(List<Customer> Items, int TotalCount)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    string? search,
    bool? isActive,
    CancellationToken cancellationToken = default)
    {
        var query = _context.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();

            query = query.Where(c =>
                c.Name.Contains(keyword) ||
                c.CustomerCode.Contains(keyword) ||
                (c.PhoneNumber != null && c.PhoneNumber.Contains(keyword)));
        }

        if (isActive.HasValue)
        {
            query = query.Where(c => c.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public void Add(Customer customer)
    {
        _context.Customers.Add(customer);
    }
}