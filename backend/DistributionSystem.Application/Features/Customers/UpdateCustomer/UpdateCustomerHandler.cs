using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Customers.UpdateCustomer;

public sealed class UpdateCustomerHandler
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerHandler(
        ICustomerRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Id <= 0)
            throw new ArgumentException("Invalid customer ID.");

        var customer = await _repository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (customer is null)
            throw new NotFoundException("Customer not found.");

        customer.UpdateDetails(
            command.Name,
            command.PhoneNumber,
            command.Address);

        customer.UpdateCreditLimit(command.CreditLimit);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}