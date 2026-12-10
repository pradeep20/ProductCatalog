using FluentValidation.TestHelper;
using Product.Application.Products.Commands.CreateProduct;
using Xunit;

namespace Product.UnitTests.Application.Products.Commands;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator;

    public CreateProductCommandValidatorTests()
    {
        _validator = new CreateProductCommandValidator();
    }

    [Fact]
    public void Validate_ValidCommand_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var command = new CreateProductCommand("Mechanical Keyboard", 120.00m, 5);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_EmptyOrNullName_ShouldHaveValidationError(string? invalidName)
    {
        // Arrange
        var command = new CreateProductCommand(invalidName!, 120.00m, 5);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-15.50)]
    public void Validate_ZeroOrNegativePrice_ShouldHaveValidationError(decimal invalidPrice)
    {
        // Arrange
        var command = new CreateProductCommand("Mouse", invalidPrice, 5);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Price)
              .WithErrorMessage("Price must be greater than zero."); // Optional message check
    }
}
