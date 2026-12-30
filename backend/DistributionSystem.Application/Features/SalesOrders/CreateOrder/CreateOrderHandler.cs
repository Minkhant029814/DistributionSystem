using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.SalesOrders.CreateOrder;

public class CreateOrderHandler
{
    private readonly ISalesOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICustomerProductPriceRepository _priceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderHandler(
        ISalesOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IWarehouseRepository warehouseRepository,
        IProductRepository productRepository,
        ICustomerProductPriceRepository priceRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _warehouseRepository = warehouseRepository;
        _productRepository = productRepository;
        _priceRepository = priceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<long> Handle(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.CustomerId <= 0 || command.WarehouseId <= 0)
            throw new ArgumentException("Invalid customer or warehouse ID.");

        if (command.Items is null || command.Items.Count == 0)
            throw new ArgumentException("Order must contain at least one item.");

        var customer = await _customerRepository.GetByIdAsync(
            command.CustomerId, cancellationToken);

        if (customer is null || !customer.IsActive)
            throw new NotFoundException("Active customer not found.");

        var warehouse = await _warehouseRepository.GetByIdAsync(
            command.WarehouseId, cancellationToken);

        if (warehouse is null || !warehouse.IsActive)
            throw new NotFoundException("Active warehouse not found.");

        var orderDate = DateTime.UtcNow;
        var orderItems = new List<SalesOrderItem>();

        foreach (var item in command.Items)
        {
            if (item.ProductId <= 0 || item.Quantity <= 0)
                throw new ArgumentException("Invalid product or quantity.");

            var product = await _productRepository.GetByIdAsync(
                item.ProductId, cancellationToken);

            if (product is null || !product.IsActive)
                throw new NotFoundException(
                    $"Active product {item.ProductId} not found.");

            var customerPrice = await _priceRepository.GetEffectivePriceAsync(
                customer.Id,
                product.Id,
                orderDate,
                cancellationToken);

            var unitPrice = customerPrice?.UnitPrice ?? product.DefaultPrice;

            orderItems.Add(new SalesOrderItem(
                product.Id,
                item.Quantity,
                unitPrice));
        }

        var orderNumber = $"ORD-{Guid.NewGuid():N}";

        var order = new SalesOrder(
            orderNumber,
            customer.Id,
            warehouse.Id,
            orderItems,
            command.PaymentType,
        command.DueDate);

        _orderRepository.Add(order);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}