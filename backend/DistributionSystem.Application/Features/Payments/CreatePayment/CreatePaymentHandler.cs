
using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Domain.Enums;

namespace DistributionSystem.Application.Features.Payments.CreatePayment;

public class CreatePaymentHandler
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentAllocationRepository _allocationRepository;
    private readonly ISalesOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentHandler(
        IPaymentRepository paymentRepository,
        IPaymentAllocationRepository allocationRepository,
        ISalesOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _allocationRepository = allocationRepository;
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<long> Handle(
        CreatePaymentCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.CustomerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        if (command.CreatedByUserId <= 0)
            throw new ArgumentException("A valid creating user is required.");

        if (command.Amount <= 0)
            throw new ArgumentException(
                "Payment amount must be greater than zero.");

        if (command.PaymentDate == default)
            throw new ArgumentException("Payment date is required.");

        if (command.Allocations is null ||
            command.Allocations.Count == 0)
            throw new ArgumentException(
                "At least one allocation is required.");

        var customer = await _customerRepository.GetByIdAsync(
            command.CustomerId, cancellationToken);

        if (customer is null || !customer.IsActive)
            throw new NotFoundException("Active customer not found.");

        var payment = new Payment(
            command.CustomerId,
            command.CreatedByUserId,
            command.Amount,
            command.Method,
            command.PaymentDate,
            command.ReferenceNumber);

        var totalAllocation = 0m;
        var allocatedOrderIds = new HashSet<long>();

        foreach (var allocationCommand in command.Allocations)
        {
            if (allocationCommand.SalesOrderId <= 0 ||
                allocationCommand.Amount <= 0)
            {
                throw new ArgumentException(
                    "Invalid allocation details.");
            }

            if (!allocatedOrderIds.Add(
                allocationCommand.SalesOrderId))
            {
                throw new ArgumentException(
                    "Duplicate sales order allocation.");
            }

            var order = await _orderRepository.GetByIdAsync(
                allocationCommand.SalesOrderId,
                cancellationToken);

            if (order is null)
                throw new NotFoundException(
                    "Sales order not found.");

            if (order.CustomerId != command.CustomerId)
                throw new ConflictException(
                    "Sales order does not belong to this customer.");

            if (order.paymentType != OrderPaymentType.Credit)
                throw new ConflictException(
                    "Payment allocation is only allowed for credit orders.");

            if (order.Status != OrderStatus.Dispatched &&
                order.Status != OrderStatus.Delivered)
            {
                throw new ConflictException(
                    "Payment can only be allocated to dispatched or delivered orders.");
            }

            var previouslyAllocated =
                await _allocationRepository.GetTotalAllocatedAsync(
                    order.Id, cancellationToken);

            var outstandingAmount =
                order.TotalAmount - previouslyAllocated;

            var allocationAmount = decimal.Round(
                allocationCommand.Amount,
                2,
                MidpointRounding.AwayFromZero);

            if (allocationAmount > outstandingAmount)
                throw new ConflictException(
                    "Allocation exceeds the order's outstanding amount.");

            totalAllocation += allocationAmount;

            payment.AddAllocation(
                new PaymentAllocation(
                    order.Id,
                    allocationAmount));
        }

        if (totalAllocation > command.Amount)
            throw new ConflictException(
                "Total allocation exceeds payment amount.");

        _paymentRepository.Add(payment);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return payment.Id;
    }
}
