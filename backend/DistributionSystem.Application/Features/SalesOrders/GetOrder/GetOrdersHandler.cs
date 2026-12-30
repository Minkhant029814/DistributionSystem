using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Application.Common.Models;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.SalesOrders.GetOrders;

public class GetOrdersHandler
{
    private readonly ISalesOrderRepository _repository;

    public GetOrdersHandler(ISalesOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<SalesOrder>> Handle(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Invalid page number.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");

        var result = await _repository.GetPagedAsync(
            pageNumber,
            pageSize,
            cancellationToken);

        var totalPages = (int)Math.Ceiling(
            result.TotalCount / (double)pageSize);

        return new PagedResult<SalesOrder>(
            result.Items,
            pageNumber,
            pageSize,
            result.TotalCount,
            totalPages);
    }
}