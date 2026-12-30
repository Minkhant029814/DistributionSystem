
using DistributionSystem.API.Contracts.Requests;
using DistributionSystem.API.Contracts.Responses;
using DistributionSystem.Application.Features.Products.CreateProduct;
using DistributionSystem.Application.Features.Products.DeactivateProduct;
using DistributionSystem.Application.Features.Products.GetProductById;
using DistributionSystem.Application.Features.Products.GetProducts;
using DistributionSystem.Application.Features.Products.UpdateProduct;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistributionSystem.API.Controllers;

[Authorize(Roles = "Admin,Manager,Staff")]
[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createProductHandler;
    private readonly GetProductByIdHandler _getProductByIdHandler;
    private readonly GetProductsHandler _getProductsHandler;

    private readonly UpdateProductHandler _updateProductHandler;
    private readonly DeactivateProductHandler _deactivateProductHandler;

    public ProductsController(
        CreateProductHandler createProductHandler,
        GetProductByIdHandler getProductByIdHandler,
        GetProductsHandler getProductsHandler,
        UpdateProductHandler updateProductHandler,
        DeactivateProductHandler deactivateProductHandler)
    {
        _createProductHandler = createProductHandler;
        _getProductByIdHandler = getProductByIdHandler;
        _getProductsHandler = getProductsHandler;
        _updateProductHandler = updateProductHandler;
        _deactivateProductHandler = deactivateProductHandler;
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ProductResponse>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.SKU,
            request.Name,
            request.Description,
            request.DefaultPrice,
            request.Unit,
            request.MinimumStockLevel);

        var productId = await _createProductHandler.HandleAsync(
            command,
            cancellationToken);

        var response = new ProductResponse(
            productId,
            request.SKU.Trim(),
            request.Name.Trim(),
            string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),
            request.DefaultPrice,
            request.Unit.Trim(),
            request.MinimumStockLevel,
            true,
            DateTime.UtcNow);

        return CreatedAtAction(
            nameof(GetById),
            new { id = productId },
            response);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
    long id,
    CancellationToken cancellationToken)
    {
        var product = await _getProductByIdHandler.HandleAsync(
            id,
            cancellationToken);

        var response = new ProductResponse(
            product.Id,
            product.SKU,
            product.Name,
            product.Description,
            product.DefaultPrice,
            product.Unit,
            product.MinimumStockLevel,
            product.IsActive,
            product.CreatedAt);

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
     [FromQuery] int pageNumber = 1,
     [FromQuery] int pageSize = 10,
     [FromQuery] string? search = null,
     [FromQuery] bool? isActive = true,
     CancellationToken cancellationToken = default)
    {
        var query = new ProductQuery(
            pageNumber,
            pageSize,
            search,
            isActive);

        var result = await _getProductsHandler.HandleAsync(
            query,
            cancellationToken);

        var response = new
        {
            result.PageNumber,
            result.PageSize,
            result.TotalCount,
            result.TotalPages,
            Items = result.Items.Select(p => new ProductResponse(
                p.Id,
                p.SKU,
                p.Name,
                p.Description,
                p.DefaultPrice,
                p.Unit,
                p.MinimumStockLevel,
                p.IsActive,
                p.CreatedAt
            ))
        };

        return Ok(response);
    }
    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
    long id,
    UpdateProductRequest request,
    CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.DefaultPrice,
            request.Unit,
            request.MinimumStockLevel);

        await _updateProductHandler.HandleAsync(
            command,
            cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
    long id,
    CancellationToken cancellationToken)
    {
        await _deactivateProductHandler.HandleAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}
