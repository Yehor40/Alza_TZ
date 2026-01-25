using Alza_TZ.Application.Common.DTOs;
using Alza_TZ.Infrastructure.Persistence;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Alza_TZ.Application.Features.Products.Queries.GetAll;

public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, List<ProductResponse>>
{
    private readonly ProductsContext _context;
    private readonly IMapper _mapper;

    public GetAllProductsHandler(ProductsContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ProductResponse>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .ProjectTo<ProductResponse>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
