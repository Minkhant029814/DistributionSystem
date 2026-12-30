using DistributionSystem.Application.Common.Models;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Customers.GetCustomers;

public sealed class GetCustomersHandler
{
    private readonly ICustomerRepository _repository;

    public GetCustomersHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<Customer>> HandleAsync(
        CustomerQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.PageNumber < 1)
            throw new ArgumentException("Invalid page number.");

        if (query.PageSize < 1 || query.PageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");

        var (items, totalCount) = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.Search,
            query.IsActive,
            cancellationToken);

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)query.PageSize);

        return new PagedResult<Customer>(
            items,
            query.PageNumber,
            query.PageSize,
            totalCount,
            totalPages);
    }
}