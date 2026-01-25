using FluentValidation;

namespace Alza_TZ.Application.Features.Products.Commands.UpdateDescription;

public class UpdateProductDescriptionCommandValidator : AbstractValidator<UpdateProductDescriptionCommand>
{
    public UpdateProductDescriptionCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
    }
}
