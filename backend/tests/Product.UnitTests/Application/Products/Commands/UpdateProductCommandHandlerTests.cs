using Moq;
using Product.Application.Products.Commands.UpdateProduct;
using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.UnitTests.Application.Products.Commands;

public class UpdateProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly UpdateProductCommandHandler _handler;

    public UpdateProductCommandHandlerTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _handler = new UpdateProductCommandHandler(_mockRepo.Object);
    }

    [Theory]
    [InlineData(1, "Mechanical Keyboard", 120.00, 15)]
    [InlineData(999, "Wireless Mouse", 45.50, 0)]
    public async Task Handle_ValidCommand_UpdatesProductAndReturnsUnit(
        int productId,
        string name,
        decimal price,
        int stock)
    {
        // Arrange
        _mockRepo
            .Setup(r => r.UpdateAsync(It.IsAny<ProductItem>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateProductCommand(productId, name, price, stock);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockRepo.Verify(
            r => r.UpdateAsync(It.Is<ProductItem>(p =>
                p.Id == productId &&
                p.Name == name &&
                p.Price == price &&
                p.Stock == stock)),
            Times.Once);
    }
}
