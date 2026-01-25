using Alza_TZ.Application.Common.DTOs;
using MediatR;

namespace Alza_TZ.Application.Features.Products.Queries.GetPaginated;

public record GetPaginatedProductsQuery(int PageNumber, int PageSize) : IRequest<PagedResult<ProductResponse>>;
