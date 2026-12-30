using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Customers.DeactivateCustomer;

public sealed class DeactivateCustomerHandler
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateCustomerHandler(
        ICustomerRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid customer ID.");

        var customer = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (customer is null)
            throw new NotFoundException("Customer not found.");

        customer.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}