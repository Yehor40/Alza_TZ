using Alza_TZ.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Alza_TZ.Application.Features.Products.Commands.UpdateDescription;

public class UpdateProductDescriptionHandler : IRequestHandler<UpdateProductDescriptionCommand>
{
    private readonly ProductsContext _context;
    private readonly ILogger<UpdateProductDescriptionHandler> _logger;
    private readonly IValidator<UpdateProductDescriptionCommand> _validator;

    public UpdateProductDescriptionHandler(ProductsContext context, ILogger<UpdateProductDescriptionHandler> logger, IValidator<UpdateProductDescriptionCommand> validator)
    {
        _context = context;
        _logger = logger;
        _validator = validator;
    }

    public async Task Handle(UpdateProductDescriptionCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        _logger.LogInformation("Updating product description - ProductId: {ProductId}", request.Id);

        var product = await _context.Products.SingleOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        
        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found for update", request.Id);
            throw new KeyNotFoundException($"Product {request.Id} not found");
        }

        product.Description = request.Description;

        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Successfully updated product description - ProductId: {ProductId}", request.Id);
    }
}
