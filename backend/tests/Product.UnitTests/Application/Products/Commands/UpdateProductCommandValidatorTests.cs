using FluentValidation.TestHelper;
using Product.Application.Products.Commands.UpdateProduct;
using Xunit;

namespace Product.UnitTests.Application.Products.Commands;

public class UpdateProductCommandValidatorTests
{
    private readonly UpdateProductCommandValidator _validator;

    public UpdateProductCommandValidatorTests()
    {
        _validator = new UpdateProductCommandValidator();
    }

    [Theory]
    [InlineData(1, "Mechanical Keyboard", 120.00, 15)]
    [InlineData(999, "Wireless Mouse", 45.50, 0)]
    public void Validate_ValidCommand_ShouldNotHaveValidationErrors(
        int productId,
        string name,
        decimal price,
        int stock)
    {
        // Arrange
        var command = new UpdateProductCommand(productId, name, price, stock);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_InvalidId_ShouldHaveValidationError(int invalidId)
    {
        // Arrange
        var command = new UpdateProductCommand(invalidId, "Mechanical Keyboard", 120.00m, 10);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_EmptyOrNullName_ShouldHaveValidationError(string? invalidName)
    {
        // Arrange
        var command = new UpdateProductCommand(1, invalidName!, 120.00m, 10);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10.50)]
    public void Validate_ZeroOrNegativePrice_ShouldHaveValidationError(decimal invalidPrice)
    {
        // Arrange
        var command = new UpdateProductCommand(1, "Mechanical Keyboard", invalidPrice, 10);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-50)]
    public void Validate_NegativeStock_ShouldHaveValidationError(int invalidStock)
    {
        // Arrange
        var command = new UpdateProductCommand(1, "Mechanical Keyboard", 120.00m, invalidStock);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Stock);
    }
}
