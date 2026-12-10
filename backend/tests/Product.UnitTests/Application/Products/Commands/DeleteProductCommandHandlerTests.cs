using Moq;
using Xunit;
using Product.Application.Products.Commands.DeleteProduct;
using Product.Domain.Interfaces;

namespace Product.UnitTests.Application.Products.Commands;

public class DeleteProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly DeleteProductCommandHandler _handler;

    public DeleteProductCommandHandlerTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _handler = new DeleteProductCommandHandler(_mockRepo.Object);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(999)]
    public async Task Handle_ProductId_DeletesByIdAndReturnsUnit(int productId)
    {
        // Arrange
        _mockRepo
            .Setup(r => r.DeleteAsync(productId))
            .Returns(Task.CompletedTask);

        var command = new DeleteProductCommand(productId);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockRepo.Verify(r => r.DeleteAsync(productId), Times.Once);
    }
}
