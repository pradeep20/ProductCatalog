using Moq;
using Product.Application.Products.Commands.CreateProduct;
using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.UnitTests.Application.Products.Commands;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _handler = new CreateProductCommandHandler(_mockRepo.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_AddsProductAndReturnsId()
    {
        // Arrange
        var command = new CreateProductCommand("Gaming Monitor", 350.00m, 10);

        _mockRepo
            .Setup(r => r.AddAsync(It.IsAny<ProductItem>()))
            .ReturnsAsync((ProductItem product) =>
            {
                product.Id = 42;
                return product;
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(42, result.Id);
        Assert.Equal("Gaming Monitor", result.Name);
        Assert.Equal(350.00m, result.Price);
        Assert.Equal(10, result.Stock);
        _mockRepo.Verify(
            r => r.AddAsync(
                It.Is<ProductItem>(p => p.Name == "Gaming Monitor" &&
                    p.Price == 350.00m && p.Stock == 10)),
            Times.Once);
    }
}
