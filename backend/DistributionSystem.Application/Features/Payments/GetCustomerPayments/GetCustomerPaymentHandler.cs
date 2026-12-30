
using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Payments.GetCustomerPayments;

public class GetCustomerPaymentsHandler
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IPaymentRepository _paymentRepository;

    public GetCustomerPaymentsHandler(
        ICustomerRepository customerRepository,
        IPaymentRepository paymentRepository)
    {
        _customerRepository = customerRepository;
        _paymentRepository = paymentRepository;
    }

    public async Task<List<Payment>> Handle(
        long customerId,
        CancellationToken cancellationToken = default,
        long? createdByUserId = null)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        var customer = await _customerRepository.GetByIdAsync(
            customerId, cancellationToken);

        if (customer is null)
            throw new NotFoundException("Customer not found.");

        return await _paymentRepository.GetByCustomerIdAsync(
            customerId, cancellationToken, createdByUserId);
    }
}
