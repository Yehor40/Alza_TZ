using Alza_TZ.Application.Common.DTOs;
using MediatR;

namespace Alza_TZ.Application.Features.Products.Queries.GetById;

public record GetProductByIdQuery(int Id) : IRequest<ProductResponse?>;
