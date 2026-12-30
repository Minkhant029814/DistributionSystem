
using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Products.CreateProduct;

public sealed class CreateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<long> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Check duplicate SKU
        var skuExists = await _productRepository.ExistsBySkuAsync(
            command.SKU,
            cancellationToken);

        if (skuExists)
            throw new ConflictException(
                "Product SKU already exists.");

        // 2. Create Domain Entity
        var product = new Product(
            command.SKU,
            command.Name,
            command.Description,
            command.DefaultPrice,
            command.Unit,
            command.MinimumStockLevel);

        // 3. Add to Repository
        _productRepository.Add(product);

        // 4. Save Database Changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 5. Return generated ID
        return product.Id;
    }
}
