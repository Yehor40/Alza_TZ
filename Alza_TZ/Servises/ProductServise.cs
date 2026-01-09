using Alza_TZ.Data;
using Alza_TZ.DTOs;
using Alza_TZ.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Alza_TZ.Servises;

public class ProductServise:IProductServise
{
    private readonly ProductsContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductServise> _logger;

    public ProductServise(ProductsContext context, IMapper mapper, ILogger<ProductServise> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<ProductResponse>> GetAllProductsAsync()
    {
        try
        {
            return await _context.Products
                .AsNoTracking() // Performance boost for read-only queries
                .ProjectTo<ProductResponse>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving all products");
            throw;
        }
    }

    public async Task<PagedResult<ProductResponse>> GetAllProductsPaginatedAsync(int pageNumber, int pageSize)
    {
        try
        {
            _logger.LogInformation("Retrieving paginated products - Page: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
            
            var totalItems = await _context.Products.CountAsync(); 
        
            var products = await _context.Products
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<ProductResponse>(_mapper.ConfigurationProvider) // Faster than manual mapping
                .ToListAsync();

            _logger.LogInformation("Successfully retrieved {Count} products (Page {PageNumber} of {TotalPages})", 
                products.Count, pageNumber, (int)Math.Ceiling(totalItems / (double)pageSize));

            return new PagedResult<ProductResponse>
            {
                Items = products,
                TotalItems = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving paginated products - Page: {PageNumber}, PageSize: {PageSize}", 
                pageNumber, pageSize);
            throw;
        }
    }

    public async Task<ProductResponse?> GetProductByIdAsync(int id)
    {
        try
        {
            var product = await _context.Products.FindAsync(id);
            return _mapper.Map<ProductResponse>(product);  
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving product with ID: {ProductId}", id);
            throw;
        }
    }

    public async Task UpdateDescriptionAsync(int id, DescriptionUpdateRequest desc, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Updating product description - ProductId: {ProductId}", id);

            var product = await _context.Products.SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for update", id);
                throw new KeyNotFoundException($"Product {id} not found");
            }

            product.Description = desc.Description;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Successfully updated product description - ProductId: {ProductId}", id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error occurred while updating product description - ProductId: {ProductId}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating product description - ProductId: {ProductId}", id);
            throw;
        }
    }
}