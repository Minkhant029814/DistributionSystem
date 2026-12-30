using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Domain.Enums;
namespace DistributionSystem.Application.Features.SalesOrders.ConfirmOrder;

public class ConfirmOrderHandler
{
    private readonly ISalesOrderRepository _orderRepository;
    private readonly IInventoryRepository _inventoryRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ConfirmOrderHandler(
        ISalesOrderRepository orderRepository,
        IInventoryRepository inventoryRepository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _inventoryRepository = inventoryRepository;
        _unitOfWork = unitOfWork;
        _customerRepository = customerRepository;
    }

    public async Task Handle(
        ConfirmOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.OrderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (command.UserId <= 0)
            throw new ArgumentException("Invalid user ID.");

        var order = await _orderRepository.GetByIdAsync(
            command.OrderId,
            cancellationToken);

        if (order is null)
            throw new NotFoundException("Sales order not found.");

        var customer = await _customerRepository.GetByIdAsync(
                    order.CustomerId,
                    cancellationToken);

        if (customer is null || !customer.IsActive)
            throw new ConflictException("Customer is inactive or unavailable.");

        var overdueOverrideApplied = false;
        if (order.paymentType == OrderPaymentType.Credit)
        {
            var hasOverdue = await _orderRepository.HasOverdueOrdersAsync(
                order.CustomerId,
                DateTime.UtcNow,
                cancellationToken);

            if (hasOverdue)
            {
                if (!command.CanOverrideOverdueCredit)
                    throw new ConflictException(
                        "Customer has overdue credit orders.");

                if (string.IsNullOrWhiteSpace(command.OverrideReason))
                    throw new ConflictException(
                        "A reason is required to override overdue credit restrictions.");

                overdueOverrideApplied = true;
            }

            var outstanding = await _orderRepository
                .GetCustomerOutstandingCreditAsync(
                    order.CustomerId,
                    cancellationToken);

            if (outstanding + order.TotalAmount > customer.CreditLimit)
                throw new ConflictException(
                    "Customer credit limit exceeded.");
        }
        foreach (var item in order.Items)
        {
            var inventory = await _inventoryRepository
                .GetByWarehouseAndProductAsync(
                    order.WarehouseId,
                    item.ProductId,
                    cancellationToken);

            if (inventory is null)
                throw new InvalidOperationException(
                    $"Inventory not found for product ID {item.ProductId}.");



            inventory.Reserve(item.Quantity);

            var transaction = new InventoryTransaction(
                order.WarehouseId,
                item.ProductId,
                InventoryTransactionType.Reservation,
                item.Quantity,
                order.Id,
                order.OrderNumber,
                "Stock reserved for sales order.");

            _inventoryRepository.AddTransaction(transaction);
        }

        order.Confirm();

        var historyNotes = overdueOverrideApplied
            ? $"Overdue credit override: {command.OverrideReason!.Trim()}"
            : "Order confirmed.";

        var history = new OrderStatusHistory(
            order.Id,
            order.Status,
            command.UserId,
            historyNotes);

        _orderRepository.AddStatusHistory(history);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}