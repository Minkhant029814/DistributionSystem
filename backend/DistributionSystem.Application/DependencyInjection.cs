using DistributionSystem.Application.Features.Authentication.Login;
using DistributionSystem.Application.Features.Customers.CreateCustomer;
using DistributionSystem.Application.Features.Customers.DeactivateCustomer;
using DistributionSystem.Application.Features.Customers.GetCustomerById;
using DistributionSystem.Application.Features.Customers.GetCustomers;
using DistributionSystem.Application.Features.Customers.UpdateCustomer;
using DistributionSystem.Application.Features.CustomerPortal;
using DistributionSystem.Application.Features.Inventory.AdjustStock;
using DistributionSystem.Application.Features.Inventory.GetInventory;
using DistributionSystem.Application.Features.Inventory.GetInventoryTransactions;
using DistributionSystem.Application.Features.Inventory.StockIn;
using DistributionSystem.Application.Features.Payments.CreatePayment;
using DistributionSystem.Application.Features.Payments.GetCustomerPayments;
using DistributionSystem.Application.Features.Payments.GetPaymentById;
using DistributionSystem.Application.Features.Products.CreateProduct;
using DistributionSystem.Application.Features.Products.DeactivateProduct;
using DistributionSystem.Application.Features.Products.GetProductById;
using DistributionSystem.Application.Features.Products.GetProducts;
using DistributionSystem.Application.Features.Products.UpdateProduct;
using DistributionSystem.Application.Features.SalesOrders.ConfirmOrder;
using DistributionSystem.Application.Features.SalesOrders.CreateOrder;
using DistributionSystem.Application.Features.SalesOrders.GetOrderById;
using DistributionSystem.Application.Features.SalesOrders.GetOrders;
using DistributionSystem.Application.Features.Warehouses.CreateWarehouse;
using DistributionSystem.Application.Features.Warehouses.DeactivateWarehouse;
using DistributionSystem.Application.Features.Warehouses.GetWarehouseById;
using DistributionSystem.Application.Features.Warehouses.GetWarehouses;
using DistributionSystem.Application.Features.Users.BootstrapAdmin;
using DistributionSystem.Application.Features.Users.CreateUser;
using DistributionSystem.Application.Features.Users.DeactivateUser;
using DistributionSystem.Application.Features.Users.GetCurrentUser;
using DistributionSystem.Application.Features.Users.GetUserById;
using DistributionSystem.Application.Features.Users.GetUsers;
using DistributionSystem.Application.Features.Users.UpdateUser;
using Microsoft.Extensions.DependencyInjection;

namespace DistributionSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ConfirmOrderHandler>();
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<GetProductByIdHandler>();
        services.AddScoped<GetProductsHandler>();
        services.AddScoped<UpdateProductHandler>();
        services.AddScoped<DeactivateProductHandler>();
        services.AddScoped<CreateCustomerHandler>();
        services.AddScoped<GetCustomerByIdHandler>();
        services.AddScoped<GetCustomersHandler>();
        services.AddScoped<UpdateCustomerHandler>();
        services.AddScoped<DeactivateCustomerHandler>();

        services.AddScoped<CreateWarehouseHandler>();
        services.AddScoped<GetWarehouseByIdHandler>();
        services.AddScoped<GetWarehousesHandler>();
        services.AddScoped<DeactivateWarehouseHandler>();

        //Inventory
        services.AddScoped<StockInHandler>();
        services.AddScoped<GetInventoryHandler>();
        services.AddScoped<AdjustStockHandler>();
        services.AddScoped<GetInventoryTransactionsHandler>();

        services.AddScoped<CreateOrderHandler>();
        services.AddScoped<GetOrdersHandler>();
        services.AddScoped<GetOrderByIdHandler>();
        services.AddScoped<ConfirmOrderHandler>();
        services.AddScoped<CreatePaymentHandler>();

        services.AddScoped<GetPaymentByIdHandler>();
        services.AddScoped<GetCustomerPaymentsHandler>();

        //Authentication and user management
        services.AddScoped<LoginHandler>();
        services.AddScoped<BootstrapAdminHandler>();
        services.AddScoped<GetCurrentUserHandler>();
        services.AddScoped<GetCustomerPortalHandler>();
        services.AddScoped<CreateUserHandler>();
        services.AddScoped<GetUsersHandler>();
        services.AddScoped<GetUserByIdHandler>();
        services.AddScoped<UpdateUserHandler>();
        services.AddScoped<DeactivateUserHandler>();
        return services;
    }
}