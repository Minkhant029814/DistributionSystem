using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Products.DeactivateProduct;

public sealed class DeactivateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateProductHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (product is null)
            throw new NotFoundException("Product not found.");

        product.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}