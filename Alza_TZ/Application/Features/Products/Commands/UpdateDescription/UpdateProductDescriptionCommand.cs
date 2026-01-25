using MediatR;

namespace Alza_TZ.Application.Features.Products.Commands.UpdateDescription;

public record UpdateProductDescriptionCommand(int Id, string Description) : IRequest;
