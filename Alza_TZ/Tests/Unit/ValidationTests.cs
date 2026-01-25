using Alza_TZ.Application.Features.Products.Commands.UpdateDescription;
using FluentValidation.TestHelper;
using Xunit;

namespace Alza_TZ.Tests.Unit;

public class ValidationTests
{
    private readonly UpdateProductDescriptionCommandValidator _validator;

    public ValidationTests()
    {
        _validator = new UpdateProductDescriptionCommandValidator();
    }

    [Fact]
    public void Should_Have_Error_When_Description_Is_Empty()
    {
        var model = new UpdateProductDescriptionCommand(1, "");
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_Have_Error_When_Id_Is_Zero()
    {
        var model = new UpdateProductDescriptionCommand(0, "Valid Description");
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Model_Is_Valid()
    {
        var model = new UpdateProductDescriptionCommand(1, "Valid Description");
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(x => x.Description);
        result.ShouldNotHaveValidationErrorFor(x => x.Id);
    }
}
