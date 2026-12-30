using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Products.GetProductById;

public sealed class GetProductByIdHandler
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product> HandleAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid product ID.");

        var product = await _productRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (product is null)
            throw new NotFoundException("Product not found.");

        return product;
    }
}