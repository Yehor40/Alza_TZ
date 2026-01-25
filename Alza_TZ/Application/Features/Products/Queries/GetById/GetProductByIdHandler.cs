using Alza_TZ.Application.Common.DTOs;
using Alza_TZ.Infrastructure.Persistence;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Alza_TZ.Application.Features.Products.Queries.GetById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductResponse?>
{
    private readonly ProductsContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetProductByIdHandler> _logger;

    public GetProductByIdHandler(ProductsContext context, IMapper mapper, ILogger<GetProductByIdHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ProductResponse?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);
        
        if (product == null)
            _logger.LogWarning("Product with ID {ProductId} not found", request.Id);

        return _mapper.Map<ProductResponse>(product);
    }
}
