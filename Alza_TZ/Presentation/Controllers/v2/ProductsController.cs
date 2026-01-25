using Alza_TZ.Application.Common.DTOs;
using Alza_TZ.Application.Features.Products.Queries.GetPaginated;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Alza_TZ.Controllers.v2;

/// <summary>
/// Controller for managing products with pagination support.
/// </summary>
/// <remarks>
/// This controller provides endpoints for retrieving products with pagination.
/// It supports API versioning and is accessible under the "api/v2/products" route.
/// </remarks>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("2.0")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves products with pagination.
    /// </summary>
    /// <param name="pageNumber">The page number (starts at 1). Default is 1.</param>
    /// <param name="pageSize">The number of items per page. Default is 10.</param>
    /// <returns>A paged result containing products and pagination metadata.</returns>
    /// <response code="200">Returns the paged list of products with metadata.</response>
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/v2/products/paginated?pageNumber=1&amp;pageSize=5
    ///
    /// </remarks>
    [HttpGet("paginated")]
    [MapToApiVersion("2.0")]
    [ProducesResponseType(typeof(PagedResult<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaginated([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetPaginatedProductsQuery(pageNumber, pageSize);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
