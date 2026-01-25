using Alza_TZ.Application.Common.DTOs;
using Alza_TZ.Application.Features.Products.Commands.UpdateDescription;
using Alza_TZ.Application.Features.Products.Queries.GetAll;
using Alza_TZ.Application.Features.Products.Queries.GetById;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Alza_TZ.Controllers.v1;

/// <summary>
/// Controller for managing products in the system.
/// </summary>
/// <remarks>
/// This controller provides endpoints for retrieving and updating product information.
/// It supports API versioning and is accessible under the "api/v1/products" route.
/// </remarks>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves all products.
    /// </summary>
    /// <returns>A list of products.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProductResponse>), StatusCodes.Status200OK)]
    [MapToApiVersion("1.0")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllProductsQuery());
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a specific product by unique ID.
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <returns>The product details if found; otherwise, NotFound.</returns>
    /// <response code="200">Returns the product details.</response>
    /// <response code="404">Product with the specified ID was not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [MapToApiVersion("1.0")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetProductByIdQuery(id));
        if (result == null) 
            return NotFound();
        
        return Ok(result);
    }

    /// <summary>
    /// Updates the description of a specific product.
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <param name="request">The description update request containing the new description.</param>
    /// <returns>NoContent if successful.</returns>
    /// <response code="204">Description updated successfully.</response>
    /// <response code="400">Invalid request data or validation failed.</response>
    /// <response code="404">Product with the specified ID was not found.</response>
    [HttpPatch("{id}/description")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [MapToApiVersion("1.0")]
    public async Task<IActionResult> UpdateDescription(int id, [FromBody] DescriptionUpdateRequest request)
    {
        var command = new UpdateProductDescriptionCommand(id, request.Description);
        await _mediator.Send(command);
        return NoContent();
    }
}
