using Alza_TZ.Application.Common.DTOs;
using MediatR;

namespace Alza_TZ.Application.Features.Products.Queries.GetAll;

public record GetAllProductsQuery : IRequest<List<ProductResponse>>;
