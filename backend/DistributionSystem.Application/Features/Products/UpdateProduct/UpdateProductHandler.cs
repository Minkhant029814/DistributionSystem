using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Products.UpdateProduct;

public sealed class UpdateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        UpdateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (product is null)
            throw new NotFoundException("Product not found.");

        product.UpdateDetails(
            command.Name,
            command.Description,
            command.Unit,
            command.MinimumStockLevel);

        product.UpdatePrice(command.DefaultPrice);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}