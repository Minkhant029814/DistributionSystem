using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Customers.CreateCustomer;

public sealed class CreateCustomerHandler
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerHandler(
        ICustomerRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<long> HandleAsync(
        CreateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        if (await _repository.ExistsByCodeAsync(
            command.CustomerCode,
            cancellationToken))
        {
            throw new ConflictException("Customer code already exists.");
        }

        var customer = new Customer(
            command.CustomerCode,
            command.Name,
            command.PhoneNumber,
            command.Address,
            command.CreditLimit);

        _repository.Add(customer);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}