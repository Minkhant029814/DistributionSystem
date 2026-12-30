using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Customers.GetCustomerById;

public sealed class GetCustomerByIdHandler
{
    private readonly ICustomerRepository _repository;

    public GetCustomerByIdHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Customer> HandleAsync(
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

        return customer;
    }
}