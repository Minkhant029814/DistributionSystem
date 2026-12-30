using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.SalesOrders.GetOrderById;

public class GetOrderByIdHandler
{
    private readonly ISalesOrderRepository _repository;

    public GetOrderByIdHandler(ISalesOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<SalesOrder> Handle(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid order ID.");

        var order = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (order is null)
            throw new NotFoundException("Sales order not found.");

        return order;
    }
}