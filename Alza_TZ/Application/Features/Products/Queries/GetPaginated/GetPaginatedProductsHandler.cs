using Alza_TZ.Application.Common.DTOs;
using Alza_TZ.Infrastructure.Persistence;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Alza_TZ.Application.Features.Products.Queries.GetPaginated;

public class GetPaginatedProductsHandler : IRequestHandler<GetPaginatedProductsQuery, PagedResult<ProductResponse>>
{
    private readonly ProductsContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetPaginatedProductsHandler> _logger;

    public GetPaginatedProductsHandler(ProductsContext context, IMapper mapper, ILogger<GetPaginatedProductsHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<ProductResponse>> Handle(GetPaginatedProductsQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving paginated products - Page: {PageNumber}, PageSize: {PageSize}",
            request.PageNumber, request.PageSize);

        var totalItems = await _context.Products.CountAsync(cancellationToken);

        var products = await _context.Products
            .AsNoTracking()
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<ProductResponse>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Successfully retrieved {Count} products (Page {PageNumber} of {TotalPages})",
            products.Count, request.PageNumber, (int)Math.Ceiling(totalItems / (double)request.PageSize));

        return new PagedResult<ProductResponse>
        {
            Items = products,
            TotalItems = totalItems,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
