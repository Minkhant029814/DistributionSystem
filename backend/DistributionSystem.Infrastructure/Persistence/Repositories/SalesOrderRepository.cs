
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Domain.Enums;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class SalesOrderRepository : ISalesOrderRepository
{
    private readonly DistributionDbContext _context;

    public SalesOrderRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public Task<SalesOrder?> GetByIdAsync(
        long orderId,
        CancellationToken cancellationToken = default)
    {
        return _context.SalesOrders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(
                order => order.Id == orderId,
                cancellationToken);
    }
    public void AddStatusHistory(OrderStatusHistory history)
    {
        _context.OrderStatusHistories.Add(history);
    }

    public void Add(SalesOrder order)
    {
        _context.SalesOrders.Add(order);
    }

    public async Task<(List<SalesOrder> Items, int TotalCount)> GetPagedAsync(
     int pageNumber,
     int pageSize,
     CancellationToken cancellationToken = default)
    {
        var query = _context.SalesOrders
            .AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.OrderDate)
            .ThenByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<List<SalesOrder>> GetByCustomerIdAsync(
        long customerId,
        CancellationToken cancellationToken = default)
    {
        return _context.SalesOrders
            .AsNoTracking()
            .Where(order => order.CustomerId == customerId)
            .OrderByDescending(order => order.OrderDate)
            .ThenByDescending(order => order.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetCustomerOutstandingCreditAsync(
    long customerId,
    CancellationToken cancellationToken = default)
    {
        return await _context.SalesOrders
            .Where(x =>
                x.CustomerId == customerId &&
                x.paymentType == OrderPaymentType.Credit &&
                (x.Status == OrderStatus.Confirmed ||
                 x.Status == OrderStatus.Dispatched))
            .SumAsync(x => x.TotalAmount, cancellationToken);
    }

    public async Task<bool> HasOverdueOrdersAsync(
    long customerId,
    DateTime currentDate,
    CancellationToken cancellationToken = default)
    {
        return await _context.SalesOrders
            .AnyAsync(x =>
                x.CustomerId == customerId &&
                x.paymentType == OrderPaymentType.Credit &&
                x.Status == OrderStatus.Dispatched &&
                x.DueDate.HasValue &&
                x.DueDate.Value < currentDate,
                cancellationToken);
    }
}
