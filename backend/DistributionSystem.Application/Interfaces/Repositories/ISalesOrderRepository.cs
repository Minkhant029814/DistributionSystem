using System;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface ISalesOrderRepository
{
    Task<SalesOrder?> GetByIdAsync(long orderId, CancellationToken cancellationToken = default);

    void Add(SalesOrder order);

    void AddStatusHistory(OrderStatusHistory history);
    Task<(List<SalesOrder> Items, int TotalCount)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    CancellationToken cancellationToken = default);

    Task<List<SalesOrder>> GetByCustomerIdAsync(
        long customerId,
        CancellationToken cancellationToken = default);

    Task<decimal> GetCustomerOutstandingCreditAsync(
    long customerId,
    CancellationToken cancellationToken = default);

    Task<bool> HasOverdueOrdersAsync(
        long customerId,
        DateTime currentDate,
        CancellationToken cancellationToken = default);

}
