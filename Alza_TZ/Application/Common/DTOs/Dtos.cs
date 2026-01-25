namespace Alza_TZ.Application.Common.DTOs;

/// <summary>
/// Represents a product response DTO.
/// </summary>
public class ProductResponse
{
    /// <summary>
    /// Gets or sets the product ID.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Gets or sets the product name.
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Gets or sets the URI to the product image.
    /// </summary>
    public required string ImgUri { get; set; }
    
    /// <summary>
    /// Gets or sets the product price.
    /// </summary>
    public decimal Price { get; set; }
    
    /// <summary>
    /// Gets or sets the product description.
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// Represents a paged result containing items and pagination metadata.
/// </summary>
/// <typeparam name="T">The type of items in the result.</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// Gets or sets the list of items for the current page.
    /// </summary>
    public required List<T> Items { get; set; }
    
    /// <summary>
    /// Gets or sets the total number of items across all pages.
    /// </summary>
    public int TotalItems { get; set; }
    
    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int PageNumber { get; set; }
    
    /// <summary>
    /// Gets or sets the number of items per page.
    /// </summary>
    public int PageSize { get; set; }
}

/// <summary>
/// Request model for updating a product's description.
/// </summary>
public class DescriptionUpdateRequest
{
    /// <summary>
    /// Gets or sets the new description for the product.
    /// </summary>
    /// <example>This is an updated product description.</example>
    public string Description { get; set; } = string.Empty;
}
