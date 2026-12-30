using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.CustomerPortal;

public sealed record CustomerPortalView(
    CustomerPortalCustomer Customer,
    IReadOnlyList<CustomerPortalOrder> Orders,
    IReadOnlyList<CustomerPortalPayment> Payments);

public sealed record CustomerPortalCustomer(
    string CustomerCode,
    string Name,
    string? PhoneNumber,
    string? Address,
    decimal CreditLimit);

public sealed record CustomerPortalOrder(
    string OrderNumber,
    DateTime OrderDate,
    DateTime? DueDate,
    string Status,
    string PaymentType,
    decimal TotalAmount);

public sealed record CustomerPortalPayment(
    decimal Amount,
    string Method,
    string Status,
    string? ReferenceNumber,
    DateTime PaymentDate);

public sealed class GetCustomerPortalHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    ICustomerRepository customerRepository,
    ISalesOrderRepository salesOrderRepository,
    IPaymentRepository paymentRepository)
{
    public async Task<CustomerPortalView> Handle(
        long userId,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException("Customer account is unavailable.");

        var role = await roleRepository.GetByIdAsync(user.RoleId, cancellationToken);
        if (!string.Equals(role?.Name, "Customer", StringComparison.OrdinalIgnoreCase) ||
            !user.CustomerId.HasValue)
        {
            throw new UnauthorizedAccessException("Customer portal access is required.");
        }

        var customer = await customerRepository.GetByIdAsync(
            user.CustomerId.Value, cancellationToken);
        if (customer is null || !customer.IsActive)
            throw new UnauthorizedAccessException("Customer account is unavailable.");

        var orders = await salesOrderRepository.GetByCustomerIdAsync(
            customer.Id, cancellationToken);
        var payments = await paymentRepository.GetByCustomerIdAsync(
            customer.Id, cancellationToken);

        return new CustomerPortalView(
            new CustomerPortalCustomer(
                customer.CustomerCode,
                customer.Name,
                customer.PhoneNumber,
                customer.Address,
                customer.CreditLimit),
            orders.Select(order => new CustomerPortalOrder(
                order.OrderNumber,
                order.OrderDate,
                order.DueDate,
                order.Status.ToString(),
                order.paymentType.ToString(),
                order.TotalAmount)).ToList(),
            payments.Select(payment => new CustomerPortalPayment(
                payment.Amount,
                payment.Method.ToString(),
                payment.Status.ToString(),
                payment.ReferenceNumber,
                payment.PaymentDate)).ToList());
    }
}
