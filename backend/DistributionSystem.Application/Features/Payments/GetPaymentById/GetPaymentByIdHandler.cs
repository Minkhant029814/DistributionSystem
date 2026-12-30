
using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Payments.GetPaymentById;

public class GetPaymentByIdHandler
{
    private readonly IPaymentRepository _repository;

    public GetPaymentByIdHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<Payment> Handle(
        long paymentId,
        CancellationToken cancellationToken = default,
        long? createdByUserId = null)
    {
        if (paymentId <= 0)
            throw new ArgumentException("Invalid payment ID.");

        var payment = await _repository.GetByIdAsync(
            paymentId, cancellationToken, createdByUserId);

        if (payment is null)
            throw new NotFoundException("Payment not found.");

        return payment;
    }
}
